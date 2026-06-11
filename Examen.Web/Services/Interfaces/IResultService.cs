using Examen.Models.Responses;

namespace Examen.Web.Services.Interfaces
{
    public interface IResultService
    {
        Task<SessionResult?> GetResultAsync(int pSesionId, CancellationToken pCancellationToken = default);
        Task<IEnumerable<UserExamSummaryResult>?> GetUsersAsync(CancellationToken pCancellationToken = default);
        Task<IEnumerable<SessionResult>?> GetUserSessionsAsync(int pUserId, CancellationToken pCancellationToken = default);
    }
}
