using Examen.Models.Requests;
using Examen.Models.Responses;

namespace Examen.Web.Services.Interfaces;

public interface IApplicantService
{
    Task<AuthResult?> RegisterApplicantAsync(RegisterUserRequest pRequest, CancellationToken pCancellationToken = default);
}
