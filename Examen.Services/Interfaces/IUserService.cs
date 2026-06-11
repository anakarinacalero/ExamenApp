using Examen.Models.Requests;
using Examen.Models.Responses;
using Examen.Models.Results;

namespace Examen.Services.Interfaces;

public interface IUserService
{
    Task<Result<AuthResult>> RegisterAsync(RegisterUserRequest pRequest, CancellationToken pCancellationToken);
}
