using Examen.Models.Entities;

namespace Examen.Data.Repositories.Interfaces;

public interface IAuthRepository
{
    Task<CredencialModel?> GetByEmailAsync(string pEmail, CancellationToken pCancellationToken);
    Task<CredencialModel?> GetByAuthIdAsync(int pAuthId, CancellationToken pCancellationToken);
    Task<int> CreateAsync(string pEmail, string pPasswordHash, CancellationToken pCancellationToken);
    Task UpdateLastLoginAsync(int pAuthId, CancellationToken pCancellationToken);
    Task SaveRefreshTokenAsync(int pAuthId, string pToken, DateTime pExpiresAt, CancellationToken pCancellationToken);
    Task<RefreshTokenModel?> GetRefreshTokenAsync(string pToken, CancellationToken pCancellationToken);
    Task RevokeRefreshTokenAsync(string pToken, CancellationToken pCancellationToken);
}
