using Examen.Models.Entities;

namespace Examen.Data.Repositories.Interfaces;

public interface IAdminRepository
{
    Task<AdminModel?> GetByAuthIdAsync(int pAuthId, CancellationToken pCancellationToken);
    Task<int> CreateAsync(AdminModel pAdmin, CancellationToken pCancellationToken);
    Task<bool> HasAdminAsync(CancellationToken pCancellationToken);
}
