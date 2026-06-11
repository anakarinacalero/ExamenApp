using Examen.Models.Requests;
using Examen.Models.Responses;
using Examen.Models.Results;

namespace Examen.Services.Interfaces;

public interface IAuthService
{
    Task<Result<AuthResult>> LoginAsync(LoginRequest pRequest, CancellationToken pCancellationToken);
    Task<Result<AuthResult>> RefreshAsync(string pRefreshToken, CancellationToken pCancellationToken);
    Task<Result<bool>> RevokeAsync(string pRefreshToken, CancellationToken pCancellationToken);
}
