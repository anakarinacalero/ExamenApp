using Examen.Models.Entities;

namespace Examen.Data.Repositories.Interfaces;

public interface IUserRepository
{
    Task<bool> UserIdExistsAsync(int pUserId, CancellationToken pCancellationToken);
    Task<UserModel?> GetByAuthIdAsync(int pAuthId, CancellationToken pCancellationToken);
    Task<int> CreateAsync(string pFirstName, string pLastName, int pAuthId, string pRole, string? pPhotoUrl, CancellationToken pCancellationToken);
}
