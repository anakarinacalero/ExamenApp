using Examen.Models.Requests;
using Examen.Models.Responses;
using Examen.Models.Results;

namespace Examen.Services.Interfaces
{
    public interface IExamService
    {
        Task<Result<StartExamResult>> StartExamAsync(StartExamRequest pRequest, CancellationToken pCancellationToken);
        Task<Result<IEnumerable<AnswerEvaluationResult>>> SubmitBatchAsync(int pSessionId, IEnumerable<(int CompetencyId, string AnswerText)> pAnswers, CancellationToken pCancellationToken);
        Task<Result<StartExamResult>> GetPendingSessionAsync(int pUserId, CancellationToken pCancellationToken);
    }
}
