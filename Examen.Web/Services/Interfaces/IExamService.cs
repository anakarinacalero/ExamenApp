using Examen.Models.Requests;
using Examen.Models.Responses;

namespace Examen.Web.Services.Interfaces
{
    public interface IExamService
    {
        Task<StartExamResult?> StartExamAsync(int pUserId, int pCantidad, CancellationToken pCancellationToken = default);
        Task<List<AnswerEvaluationResult>?> SubmitBatchAsync(int pSessionId, IEnumerable<SubmitAnswerRequest> pAnswers, CancellationToken pCancellationToken = default);
        Task<StartExamResult?> GetPendingSessionAsync(CancellationToken pCancellationToken = default);
    }
}
