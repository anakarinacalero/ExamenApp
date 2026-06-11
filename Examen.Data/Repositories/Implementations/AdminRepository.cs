using Dapper;
using Examen.Data.Repositories.Interfaces;
using Examen.Models.Entities;
using Microsoft.Data.SqlClient;

namespace Examen.Data.Repositories.Implementations;

public class AdminRepository : IAdminRepository
{
    private readonly string _connectionString;

    public AdminRepository(string pConnectionString)
    {
        _connectionString = pConnectionString;
    }

    private const string SqlGetByAuthId = @"
        SELECT employee_id  AS AdminId,
               auth_id      AS AuthId,
               first_name   AS FirstName,
               last_name    AS LastName,
               birth_date   AS BirthDate,
               job_position AS JobPosition,
               role         AS Role,
               photo_url    AS PhotoUrl
        FROM tDSVEMPempleadoE
        WHERE auth_id = @pAuthId;";

    private const string SqlHasAdmin = @"
        SELECT CAST(
            CASE WHEN EXISTS (
                SELECT 1 FROM tDSVEMPempleadoE WHERE role = 'Admin'
            ) THEN 1 ELSE 0 END
        AS BIT);";

    private const string SqlCreate = @"
        INSERT INTO tDSVEMPempleadoE (auth_id, first_name, last_name, birth_date, job_position, role, photo_url)
        OUTPUT INSERTED.employee_id
        VALUES (@pAuthId, @pFirstName, @pLastName, @pBirthDate, @pJobPosition, @pRole, @pPhotoUrl);";

    public async Task<AdminModel?> GetByAuthIdAsync(int pAuthId, CancellationToken pCancellationToken)
    {
        await using var connection = new SqlConnection(_connectionString);
        return await connection.QuerySingleOrDefaultAsync<AdminModel>(
            new CommandDefinition(SqlGetByAuthId, new { pAuthId }, cancellationToken: pCancellationToken));
    }

    public async Task<int> CreateAsync(AdminModel pAdmin, CancellationToken pCancellationToken)
    {
        await using var connection = new SqlConnection(_connectionString);
        return await connection.ExecuteScalarAsync<int>(
            new CommandDefinition(SqlCreate, new
            {
                pAuthId      = pAdmin.AuthId,
                pFirstName   = pAdmin.FirstName,
                pLastName    = pAdmin.LastName,
                pBirthDate   = pAdmin.BirthDate,
                pJobPosition = pAdmin.JobPosition,
                pRole        = pAdmin.Role,
                pPhotoUrl    = pAdmin.PhotoUrl
            }, cancellationToken: pCancellationToken));
    }

    public async Task<bool> HasAdminAsync(CancellationToken pCancellationToken)
    {
        await using var connection = new SqlConnection(_connectionString);
        return await connection.ExecuteScalarAsync<bool>(
            new CommandDefinition(SqlHasAdmin, cancellationToken: pCancellationToken));
    }
}
