using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using Anthropic;
using Anthropic.Models.Messages;
using Examen.Data.Repositories.Interfaces;
using Examen.Models.Entities;
using Examen.Models.Responses;
using Examen.Models.Results;
using Examen.Services.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace Examen.Services.Implementations
{
    public class ResultService : IResultService
    {
        private readonly IResultRepository _resultadoRepository;
        private readonly IExamRepository _examRepository;
        private readonly IAnthropicClient _anthropicClient;
        private readonly AnthropicSettings _settings;

        public ResultService(IResultRepository pResultadoRepository,
        IExamRepository pExamRepository, IAnthropicClient pAnthropicClient, IOptions<AnthropicSettings> pSettings)
        {
            _resultadoRepository = pResultadoRepository;
            _examRepository = pExamRepository;
            _anthropicClient = pAnthropicClient;
            _settings = pSettings.Value;
        }

        public async Task<Result<IEnumerable<AnswerEvaluationResult>>> EvaluateAndSaveAsync(int pSessionId, IEnumerable<(int CompetencyId, string AnswerText)> pAnswers, CancellationToken pCancellationToken)
        {
            var scored = new List<(ScoredAnswerRecord Record, AnswerEvaluationResult Evaluation)>();

            foreach (var (competencyId, answerText) in pAnswers)
            {
                var question = await _resultadoRepository.GetQuestionAsync(competencyId, pCancellationToken);
                if (question is null)
                    return Result<IEnumerable<AnswerEvaluationResult>>.Failure($"Competencia {competencyId} no disponible para este examen.");

                var prompt = BuildScoringPrompt(question.Skill, question.CompetencyLevel, question.QuestionText, answerText);
                //var settings = new AnthropicSettings();
                var parameters = new MessageCreateParams
                {
                    Model = _settings.Model,
                    MaxTokens = _settings.MaxTokens,
                    Messages = [new() { Role = "user", Content = prompt }]
                };
                decimal score = 0m;
                string comments = string.Empty;


                try
                {
                    var response = await _anthropicClient.Messages.Create(parameters, pCancellationToken);
                    (score, comments) = ParseAiResponse(response);
                }
                catch (HttpRequestException)
                {
                    return Result<IEnumerable<AnswerEvaluationResult>>.Failure("Servicio de IA no disponible. Intente nuevamente.");
                }

                var level = MapScoreToLevel(score);
                scored.Add((
                    new ScoredAnswerRecord(pSessionId, competencyId, answerText, score, level, comments),
                    new AnswerEvaluationResult
                    {
                        CompetencyId = competencyId,
                        Skill = question.Skill,
                        QuestionText = question.QuestionText,
                        AnswerText = answerText,
                        Score = score,
                        ExpertiseLevel = level,
                        Comments = comments
                    }
                ));
            }
                await _resultadoRepository.SaveAnswersBatchAsync(scored.Select(x => x.Record), pCancellationToken);
                await _resultadoRepository.CompleteSessionAsync(pSessionId, pCancellationToken);

                return Result<IEnumerable<AnswerEvaluationResult>>.Success(scored.Select(x => x.Evaluation));
            
        }

        public async Task<Result<SessionResult>> GetResultadoAsync(int pSessionId, CancellationToken pCancellationToken)
        {
            var existingResult = await _resultadoRepository.GetBySesionAsync(pSessionId, pCancellationToken);
            if (existingResult != null)
                return Result<SessionResult>.Success(MapToResult(existingResult));
            var session = await _examRepository.GetSessionAsync(pSessionId, pCancellationToken);
            if (session is null)
                return Result<SessionResult>.Failure($"Sesión {pSessionId} no encontrada.");
            if (session.CompletedAt is null)
                return Result<SessionResult>.Failure($"La sesión {pSessionId} aún no ha sido completada.");
            if (session.CompletedAt is null)
                return Result<SessionResult>.Failure($"La sesión {pSessionId} aún no ha sido completada.");
            decimal weightedScore;
            try
            {
                weightedScore = await _resultadoRepository.GetWeightedAverageAsync(pSessionId, pCancellationToken);
            }
            //el query puede fallar si los pesos de las competencias no están bien configurados, lo que puede causar un error aritmético al calcular el promedio ponderado
            catch (SqlException ex) when (ex.Number == 8115)
            {
                return Result<SessionResult>.Failure($"Error aritmético al calcular el promedio ponderado de la sesión {pSessionId}. Verifique los pesos de las competencias.");
            }
            //completedAt es nullable
            var duration = (int)(session.CompletedAt.Value - session.StartedAt).TotalSeconds;

            var resultado = new SesionResultadoModel
            {
                SesionId = pSessionId,
                UserId = session.UserId,
                TotalScore = weightedScore,
                GlobalLevel = MapScoreToLevel(weightedScore),
                Passed = weightedScore >= 6m,
                TotalDurationSeconds = duration,
                SkillComment = null
            };

            await _resultadoRepository.SaveAsync(resultado, pCancellationToken);

            return Result<SessionResult>.Success(MapToResult(resultado));

        }

        public async Task<Result<IEnumerable<UserExamSummaryResult>>> GetAllUserExamSummariesAsync(CancellationToken pCancellationToken)
        {
            var summaries = await _resultadoRepository.GetAllUserExamSummariesAsync(pCancellationToken);
            return Result<IEnumerable<UserExamSummaryResult>>.Success(summaries);
        }

        public async Task<Result<IEnumerable<SessionResult>>> GetUserSessionsAsync(int pUserId, CancellationToken pCancellationToken)
        {
            var sessions = await _resultadoRepository.GetByUserAsync(pUserId, pCancellationToken);
            return Result<IEnumerable<SessionResult>>.Success(sessions.Select(MapToResult));
        }

        private static SessionResult MapToResult(SesionResultadoModel pModel) =>
        new()
        {
            SesionId = pModel.SesionId,
            UserId = pModel.UserId,
            TotalScore = pModel.TotalScore,
            GlobalLevel = pModel.GlobalLevel,
            Passed = pModel.Passed,
            TotalDurationSeconds = pModel.TotalDurationSeconds,
            SkillComment = pModel.SkillComment
        };
        private static string MapScoreToLevel(decimal pScore) => pScore switch
        {
            < 6m => "Reprobado",
            < 8m => "Básico",
            < 9m => "Intermedio",
            _ => "Avanzado"
        };

        private static string BuildScoringPrompt(string pSkill, string pLevel, string pQuestion, string pAnswer) =>
            $$"""
                Actúa como evaluador técnico estricto y consistente.

                Evalúa la respuesta y asigna un puntaje entre 0 y 10.

                Habilidad: {{pSkill}}
                Nivel esperado: {{pLevel}}
                Pregunta: {{pQuestion}}
                Respuesta: {{pAnswer}}

                Reglas:
                - Evalúa SOLO el contenido proporcionado.
                - No asumas conocimiento implícito.
                - Penaliza fuertemente respuestas vagas, genéricas o con relleno.
                - Penaliza respuestas correctas pero incompletas.
                - No premies longitud, solo precisión y relevancia.
                - Usa incrementos de 0.5 (ej: 6.5, 7.0, 7.5).
                - No otorgues más de 8 si faltan elementos clave.
                - Evalúa en función del nivel esperado.
                - Si la respuesta no alcanza el nivel esperado, reduce el puntaje.

                Criterios por nivel:
                - Básico: define correctamente conceptos.
                - Intermedio: aplica correctamente en contexto.
                - Avanzado: resuelve problemas con criterio técnico y justificación.

                Escala:
                - 0–3: incorrecto o irrelevante
                - 4–6: parcialmente correcto
                - 7–8: correcto pero incompleto
                - 9–10: completo, preciso y bien justificado

                Salida:
                Devuelve SOLO JSON válido, sin texto adicional.

                Formato exacto:
                {"score": number, "comment": "máximo 20 palabras"}
                """;

        private static (decimal Score, string Comments) ParseAiResponse(Message pResponse)
        {
            var cleaned = pResponse.Content.FirstOrDefault()?.Json.GetProperty("text").GetString();

            try
            {
                var jsonMatch = Regex.Match(cleaned ?? string.Empty, @"\{.*\}", RegexOptions.Singleline);
                if (jsonMatch.Success)
                {
                    using var doc = JsonDocument.Parse(jsonMatch.Value);
                    var root = doc.RootElement;

                    var score = root.TryGetProperty("score", out var s) ? Math.Clamp(s.GetDecimal(), 0m, 10m) : 0m;
                    var comments = root.TryGetProperty("comment", out var c) ? c.GetString() ?? string.Empty : string.Empty;

                    return (score, comments);
                }
            }
            catch (JsonException) { }

            var numMatch = Regex.Match(cleaned ?? string.Empty, @"\d+(?:[.,]\d+)?");
            if (numMatch.Success)
            {
                var normalized = numMatch.Value.Replace(',', '.');
                if (decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out var fallback))
                    return (Math.Clamp(fallback, 0m, 10m), string.Empty);
            }

            return (0m, string.Empty);
        }


    }
}
