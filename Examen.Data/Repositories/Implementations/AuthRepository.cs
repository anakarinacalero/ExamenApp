using Dapper;
using Examen.Data.Repositories.Interfaces;
using Examen.Models.Entities;
using Microsoft.Data.SqlClient;

namespace Examen.Data.Repositories.Implementations;

public class AuthRepository : IAuthRepository
{
    private readonly string _connectionString;

    public AuthRepository(string pConnectionString)
    {
        _connectionString = pConnectionString;
    }

    private const string SqlGetByEmail = @"
        SELECT auth_id       AS AuthId,
               email         AS Email,
               password_hash AS PasswordHash,
               is_active     AS IsActive,
               created_at    AS CreatedAt,
               last_login_at AS LastLoginAt
        FROM tDSVAUTHcredencialE
        WHERE email = @pEmail;";

    private const string SqlGetByAuthId = @"
        SELECT auth_id       AS AuthId,
               email         AS Email,
               password_hash AS PasswordHash,
               is_active     AS IsActive,
               created_at    AS CreatedAt,
               last_login_at AS LastLoginAt
        FROM tDSVAUTHcredencialE
        WHERE auth_id = @pAuthId;";

    private const string SqlCreate = @"
        INSERT INTO tDSVAUTHcredencialE (email, password_hash)
        OUTPUT INSERTED.auth_id
        VALUES (@pEmail, @pPasswordHash);";

    private const string SqlUpdateLastLogin = @"
        UPDATE tDSVAUTHcredencialE
        SET last_login_at = SYSDATETIME()
        WHERE auth_id = @pAuthId;";

    private const string SqlSaveRefreshToken = @"
        INSERT INTO tDSVAUTHrefreshTokenD (auth_id, token, expires_at)
        VALUES (@pAuthId, @pToken, @pExpiresAt);";

    private const string SqlGetRefreshToken = @"
        SELECT token_id    AS TokenId,
               auth_id     AS AuthId,
               token       AS Token,
               expires_at  AS ExpiresAt,
               revoked_at  AS RevokedAt,
               created_at  AS CreatedAt
        FROM tDSVAUTHrefreshTokenD
        WHERE token = @pToken;";

    private const string SqlRevokeRefreshToken = @"
        UPDATE tDSVAUTHrefreshTokenD
        SET revoked_at = SYSDATETIME()
        WHERE token = @pToken;";

    public async Task<CredencialModel?> GetByEmailAsync(string pEmail, CancellationToken pCancellationToken)
    {
        await using var connection = new SqlConnection(_connectionString);
        return await connection.QuerySingleOrDefaultAsync<CredencialModel>(
            new CommandDefinition(SqlGetByEmail, new { pEmail }, cancellationToken: pCancellationToken));
    }

    public async Task<CredencialModel?> GetByAuthIdAsync(int pAuthId, CancellationToken pCancellationToken)
    {
        await using var connection = new SqlConnection(_connectionString);
        return await connection.QuerySingleOrDefaultAsync<CredencialModel>(
            new CommandDefinition(SqlGetByAuthId, new { pAuthId }, cancellationToken: pCancellationToken));
    }

    public async Task<int> CreateAsync(string pEmail, string pPasswordHash, CancellationToken pCancellationToken)
    {
        await using var connection = new SqlConnection(_connectionString);
        return await connection.ExecuteScalarAsync<int>(
            new CommandDefinition(SqlCreate, new { pEmail, pPasswordHash }, cancellationToken: pCancellationToken));
    }

    public async Task UpdateLastLoginAsync(int pAuthId, CancellationToken pCancellationToken)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.ExecuteAsync(
            new CommandDefinition(SqlUpdateLastLogin, new { pAuthId }, cancellationToken: pCancellationToken));
    }

    public async Task SaveRefreshTokenAsync(int pAuthId, string pToken, DateTime pExpiresAt, CancellationToken pCancellationToken)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.ExecuteAsync(
            new CommandDefinition(SqlSaveRefreshToken, new { pAuthId, pToken, pExpiresAt }, cancellationToken: pCancellationToken));
    }

    public async Task<RefreshTokenModel?> GetRefreshTokenAsync(string pToken, CancellationToken pCancellationToken)
    {
        await using var connection = new SqlConnection(_connectionString);
        return await connection.QuerySingleOrDefaultAsync<RefreshTokenModel>(
            new CommandDefinition(SqlGetRefreshToken, new { pToken }, cancellationToken: pCancellationToken));
    }

    public async Task RevokeRefreshTokenAsync(string pToken, CancellationToken pCancellationToken)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.ExecuteAsync(
            new CommandDefinition(SqlRevokeRefreshToken, new { pToken }, cancellationToken: pCancellationToken));
    }
}
