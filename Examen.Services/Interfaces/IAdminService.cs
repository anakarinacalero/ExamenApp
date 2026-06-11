using Examen.Models.Requests;
using Examen.Models.Results;

namespace Examen.Services.Interfaces;

public interface IAdminService
{
    Task<Result<int>> SeedAdminAsync(SeedAdminRequest pRequest, CancellationToken pCancellationToken);
}
