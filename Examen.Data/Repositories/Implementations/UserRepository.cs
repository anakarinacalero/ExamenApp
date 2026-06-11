using Dapper;
using Examen.Data.Repositories.Interfaces;
using Examen.Models.Entities;
using Microsoft.Data.SqlClient;

namespace Examen.Data.Repositories.Implementations;

public class UserRepository : IUserRepository
{
    private readonly string _connectionString;

    public UserRepository(string pConnectionString)
    {
        _connectionString = pConnectionString;
    }

    private const string SqlUserIdExists = @"
        SELECT COUNT(1)
        FROM tDSVUSRusuarioE
        WHERE user_id = @pUserId;";

    private const string SqlGetByAuthId = @"
        SELECT user_id    AS UserId,
               auth_id    AS AuthId,
               first_name AS FirstName,
               last_name  AS LastName,
               role       AS Role
        FROM tDSVUSRusuarioE
        WHERE auth_id = @pAuthId;";

    private const string SqlCreate = @"
        INSERT INTO tDSVUSRusuarioE (first_name, last_name, auth_id, role, photo_url)
        OUTPUT INSERTED.user_id
        VALUES (@pFirstName, @pLastName, @pAuthId, @pRole, @pPhotoUrl);";

    public async Task<bool> UserIdExistsAsync(int pUserId, CancellationToken pCancellationToken)
    {
        await using var connection = new SqlConnection(_connectionString);
        var count = await connection.ExecuteScalarAsync<int>(
            new CommandDefinition(SqlUserIdExists, new { pUserId }, cancellationToken: pCancellationToken));
        return count > 0;
    }

    public async Task<UserModel?> GetByAuthIdAsync(int pAuthId, CancellationToken pCancellationToken)
    {
        await using var connection = new SqlConnection(_connectionString);
        return await connection.QuerySingleOrDefaultAsync<UserModel>(
            new CommandDefinition(SqlGetByAuthId, new { pAuthId }, cancellationToken: pCancellationToken));
    }

    public async Task<int> CreateAsync(string pFirstName, string pLastName, int pAuthId, string pRole, string? pPhotoUrl, CancellationToken pCancellationToken)
    {
        await using var connection = new SqlConnection(_connectionString);
        return await connection.ExecuteScalarAsync<int>(
            new CommandDefinition(SqlCreate, new { pFirstName, pLastName, pAuthId, pRole, pPhotoUrl }, cancellationToken: pCancellationToken));
    }
}
