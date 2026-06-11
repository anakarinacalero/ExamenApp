using Examen.Data.Repositories.Interfaces;
using Examen.Models.Entities;
using Examen.Models.Requests;
using Examen.Models.Results;
using Examen.Services.Helpers;
using Examen.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace Examen.Services.Implementations;

public class AdminService : IAdminService
{
    private readonly IAuthRepository _authRepository;
    private readonly IAdminRepository _adminRepository;
    private readonly ILogger<AdminService> _logger;

    public AdminService(
        IAuthRepository pAuthRepository,
        IAdminRepository pAdminRepository,
        ILogger<AdminService> pLogger)
    {
        _authRepository  = pAuthRepository;
        _adminRepository = pAdminRepository;
        _logger          = pLogger;
    }

    public async Task<Result<int>> SeedAdminAsync(SeedAdminRequest pRequest, CancellationToken pCancellationToken)
    {
        if (await _adminRepository.HasAdminAsync(pCancellationToken))
            return Result<int>.Failure("Ya existe un administrador registrado.");

        var existing = await _authRepository.GetByEmailAsync(pRequest.Email, pCancellationToken);
        if (existing is not null)
            return Result<int>.Failure("El email ya está registrado.");

        var passwordHash = PasswordHelper.Hash(pRequest.Password);
        var authId       = await _authRepository.CreateAsync(pRequest.Email, passwordHash, pCancellationToken);

        var admin = new AdminModel
        {
            AuthId      = authId,
            FirstName   = pRequest.FirstName,
            LastName    = pRequest.LastName,
            BirthDate   = pRequest.BirthDate,
            JobPosition = pRequest.JobPosition,
            Role        = "Admin",
            PhotoUrl    = null
        };

        var adminId = await _adminRepository.CreateAsync(admin, pCancellationToken);

        _logger.LogInformation("Seed admin {AdminId} created with auth {AuthId}.", adminId, authId);

        return Result<int>.Success(adminId);
    }
}
