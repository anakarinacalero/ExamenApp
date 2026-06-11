using Examen.Models.Requests;
using Examen.Models.Responses;

namespace Examen.Web.Services.Interfaces;

public interface IAuthService
{
    Task<AuthResult?> LoginAsync(LoginRequest pRequest, CancellationToken pCancellationToken = default);
    Task<AuthResult?> RegisterAsync(RegisterUserRequest pRequest, CancellationToken pCancellationToken = default);
    Task<AuthResult?> RefreshAsync(CancellationToken pCancellationToken = default);
    Task LogoutAsync(CancellationToken pCancellationToken = default);
}
