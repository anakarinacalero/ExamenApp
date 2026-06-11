using Microsoft.Extensions.Options;
using Examen.Data.Repositories.Interfaces;
using Examen.Models.Entities;
using Examen.Models.Responses;
using Examen.Models.Results;
using Examen.Services.Interfaces;
using Anthropic;
using Anthropic.Models.Messages;

namespace Examen.Services.Implementations
{
    public class QuestionGeneratorService : IQuestionGeneratorService
    {
        private readonly ICompetencyRepository _competencyRepository;
        private readonly IQuestionRepository _questionRepository;
        private readonly IAnthropicClient _anthropicClient;
        private readonly AnthropicSettings _settings;
        public QuestionGeneratorService(ICompetencyRepository pCompetencyRepository, IQuestionRepository pQuestionRepository,
            IAnthropicClient pAnthropicClient, IOptions<AnthropicSettings> pSettings)
        {
            _competencyRepository = pCompetencyRepository;
            _questionRepository = pQuestionRepository;
            _anthropicClient = pAnthropicClient;
            _settings = pSettings.Value;
        }
        public async Task<Result<GenerateQuestionsResult>> GenerateQuestionsAsync(IEnumerable<int>? pCompetencyIds, CancellationToken pCancellationToken)
        {
            IEnumerable<CompetencyModel> competencies;
            var generated = 0;
            var failed = 0;

            if (pCompetencyIds is null || !pCompetencyIds.Any())
            {
                competencies = await _competencyRepository.GetAllCompetenciesAsync(pCancellationToken);
            }
            else
            {
                competencies = await _competencyRepository.GetCompetenciesByIds(pCompetencyIds, pCancellationToken);
                var returnedIds = competencies.Select(c => c.CompetencyId).ToHashSet();
                failed= pCompetencyIds.Count(id=>!returnedIds.Contains(id));
            }

            foreach (var competency in competencies)
            {
                try
                {
                    var questionText = await GenerateQuestionsForCompetency(competency, pCancellationToken);
                    await SaveQuestionAsync(competency.CompetencyId, questionText, pCancellationToken);
                    generated ++;
                }
                catch (Exception)
                {
                    failed ++;
                }
            }

            return Result<GenerateQuestionsResult>.Success(new GenerateQuestionsResult
            {
                Requested = generated + failed,
                Generated = generated,
                Failed = failed
            });

        }

        private async Task<string> GenerateQuestionsForCompetency(CompetencyModel pCompetency, CancellationToken pCancellationToken)
        {
            var prompt =  BuildPromt(pCompetency.Skill, pCompetency.CompetencyLevel, pCompetency.JobPosition);
            //var settings = new AnthropicSettings();
            var parameters = new MessageCreateParams
            {
                Model = _settings.Model,
                MaxTokens = _settings.MaxTokens,
                Messages = [new() { Role = "user", Content = prompt }]
            };
            var response = await _anthropicClient.Messages.Create(parameters, pCancellationToken);

            return response.Content
                    .FirstOrDefault()?.Json.GetProperty("text").GetString()?.Trim()
                    ?? string.Empty;
        }

        private async Task SaveQuestionAsync(int pCompetencyId, string pQuestionText, CancellationToken pCancellationToken)
        {
            await _questionRepository.UpsertAsync(
                new QuestionModel
                {
                    CompetencyId = pCompetencyId,
                    QuestionText = pQuestionText,
                    GeneratedAt = DateTime.UtcNow,
                    ModelUsed = _settings.Model
                },
                pCancellationToken);
        }

        public async Task<Result<IEnumerable<QuestionModel>>> GetAllQuestionsAsync(CancellationToken pCancellationToken)
        {
            var questions = await _questionRepository.GetAllAsync(pCancellationToken);
            return Result<IEnumerable<QuestionModel>>.Success(questions);
        }

        public async Task<Result<bool>> UpdateQuestionTextAsync(int pCompetencyId, string pQuestionText, CancellationToken pCancellationToken)
        {
            var rowsAffected = await _questionRepository.UpdateQuestionTextAsync(pCompetencyId, pQuestionText, pCancellationToken);
            return rowsAffected > 0
                ? Result<bool>.Success(true)
                : Result<bool>.Failure($"No existe pregunta para la competencia {pCompetencyId}.");
        }

        private static string BuildPromt(string pSkill, string pCompetencyLevel, string pJobPosition)
        {
            return
                $"""
                Actúa como evaluador técnico profesional.

                Genera UNA pregunta para medir conocimientos para un puesto de trabajo de {pJobPosition}:
            
                Evita repetir preguntas comunes o formulaciones anteriores.

                Habilidad: {pSkill}
                Nivel requerido: {pCompetencyLevel}

                Ajusta la dificultad:

                - Básico: fundamentos
                - Intermedio: aplicación práctica
                - Avanzado: casos reales
                - Experto: estrategia y liderazgo

                Reglas:
                - Clara
                - Profesional
                - Sin opciones múltiples
                - Solo devuelve la pregunta
                """;
                }
    }
}
