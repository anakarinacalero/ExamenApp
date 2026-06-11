using Examen.Data.Repositories.Interfaces;
using Examen.Models.Requests;
using Examen.Models.Responses;
using Examen.Models.Results;
using Examen.Services.Interfaces;

namespace Examen.Services.Implementations
{
    public class ExamService : IExamService
    {
        private readonly IExamRepository _examRepository;
        private readonly IUserRepository _userRepository;
        private readonly IResultService _resultService;

        public ExamService(
            IExamRepository pExamRepository,
            IUserRepository pUserRepository,
            IResultService pResultService)
        {
            _examRepository = pExamRepository;
            _userRepository = pUserRepository;
            _resultService  = pResultService;
        }

        public async Task<Result<StartExamResult>> StartExamAsync(StartExamRequest pRequest, CancellationToken pCancellationToken)
        {
            var userExists = await _userRepository.UserIdExistsAsync(pRequest.UserId, pCancellationToken);
            if (!userExists)
                return Result<StartExamResult>.Failure("Usuario no autorizado para iniciar el examen.");

            if (pRequest.Cantidad <= 0)
                return Result<StartExamResult>.Failure("Introduzca el número de preguntas del examen.");

            var numberOfQuestions = await _examRepository.GetNumberOfQuestions(pCancellationToken);
            if (numberOfQuestions < pRequest.Cantidad)
                return Result<StartExamResult>.Failure($"Solo hay {numberOfQuestions} preguntas disponibles.");

            var questions = await _examRepository.GetRandomQuestionsAsync(pRequest.Cantidad, pCancellationToken);

            var sessionId = await _examRepository.CreateSessionAsync(pRequest.UserId, pCancellationToken);
            await _examRepository.SaveSessionQuestionsAsync(sessionId, questions.Select(q => q.CompetencyId), pCancellationToken);

            return Result<StartExamResult>.Success(new StartExamResult
            {
                SessionId = sessionId,
                Questions = questions
            });
        }

        public async Task<Result<StartExamResult>> GetPendingSessionAsync(int pUserId, CancellationToken pCancellationToken)
        {
            var sessionId = await _examRepository.GetLatestPendingSessionIdAsync(pUserId, pCancellationToken);
            if (sessionId is null)
                return Result<StartExamResult>.Failure("No tienes ningún examen pendiente.");

            var questions = await _examRepository.GetSessionQuestionsAsync(sessionId.Value, pCancellationToken);
            return Result<StartExamResult>.Success(new StartExamResult
            {
                SessionId = sessionId.Value,
                Questions = questions
            });
        }

        public async Task<Result<IEnumerable<AnswerEvaluationResult>>> SubmitBatchAsync(int pSessionId, IEnumerable<(int CompetencyId, string AnswerText)> pAnswers, CancellationToken pCancellationToken)
        {
            var session = await _examRepository.GetSessionAsync(pSessionId, pCancellationToken);
            if (session is null)
                return Result<IEnumerable<AnswerEvaluationResult>>.Failure($"Sesión {pSessionId} no encontrada.");

            var sessionCompetencyIds = (await _examRepository.GetSessionCompetencyIdsAsync(pSessionId, pCancellationToken)).ToHashSet();
            var answeredIds          = (await _examRepository.GetAnsweredCompetencyIdsAsync(pSessionId, pCancellationToken)).ToHashSet();
            var answerList           = pAnswers.ToList();

            var invalidId = answerList.Select(a => a.CompetencyId).FirstOrDefault(id => !sessionCompetencyIds.Contains(id));
            if (invalidId != 0)
                return Result<IEnumerable<AnswerEvaluationResult>>.Failure($"La competencia {invalidId} no pertenece a esta sesión.");

            var alreadyAnsweredId = answerList.Select(a => a.CompetencyId).FirstOrDefault(id => answeredIds.Contains(id));
            if (alreadyAnsweredId != 0)
                return Result<IEnumerable<AnswerEvaluationResult>>.Failure($"La competencia {alreadyAnsweredId} ya fue respondida en esta sesión.");

            var duplicateInBatch = answerList.GroupBy(a => a.CompetencyId).FirstOrDefault(g => g.Count() > 1);
            if (duplicateInBatch is not null)
                return Result<IEnumerable<AnswerEvaluationResult>>.Failure($"La competencia {duplicateInBatch.Key} aparece más de una vez en la solicitud.");

            return await _resultService.EvaluateAndSaveAsync(pSessionId, answerList, pCancellationToken);
        }
    }
}
