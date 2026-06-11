using Examen.Data.Repositories.Interfaces;
using Examen.Models.Requests;
using Examen.Models.Responses;
using Examen.Models.Results;
using Examen.Services.Helpers;
using Examen.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace Examen.Services.Implementations;

public class AuthService : IAuthService
{
    private readonly IAuthRepository _authRepository;
    private readonly IAdminRepository _adminRepository;
    private readonly IUserRepository _userRepository;
    private readonly ITokenService _tokenService;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        IAuthRepository pAuthRepository,
        IAdminRepository pAdminRepository,
        IUserRepository pUserRepository,
        ITokenService pTokenService,
        ILogger<AuthService> pLogger)
    {
        _authRepository  = pAuthRepository;
        _adminRepository = pAdminRepository;
        _userRepository  = pUserRepository;
        _tokenService    = pTokenService;
        _logger          = pLogger;
    }

    public async Task<Result<AuthResult>> LoginAsync(LoginRequest pRequest, CancellationToken pCancellationToken)
    {
        var credentials = await _authRepository.GetByEmailAsync(pRequest.Email, pCancellationToken);
        if (credentials is null || !credentials.IsActive)
            return Result<AuthResult>.Failure("Credenciales inválidas.");

        if (!PasswordHelper.Verify(pRequest.Password, credentials.PasswordHash))
            return Result<AuthResult>.Failure("Credenciales inválidas.");

        var (entityType, entityId, firstName, lastName, role) = await ResolveEntityAsync(credentials.AuthId, pCancellationToken);
        if (entityType is null)
            return Result<AuthResult>.Failure("Credenciales inválidas.");

        var accessToken   = _tokenService.GenerateAccessToken(credentials.AuthId, entityId, role!, entityType, firstName!, lastName!);
        var refreshToken  = _tokenService.GenerateRefreshToken();
        var expiresAt     = _tokenService.GetAccessTokenExpiry();
        var refreshExpiry = _tokenService.GetRefreshTokenExpiry();

        await _authRepository.SaveRefreshTokenAsync(credentials.AuthId, refreshToken, refreshExpiry, pCancellationToken);
        await _authRepository.UpdateLastLoginAsync(credentials.AuthId, pCancellationToken);

        _logger.LogInformation("{EntityType} {EntityId} logged in successfully.", entityType, entityId);

        return Result<AuthResult>.Success(new AuthResult
        {
            AccessToken           = accessToken,
            RefreshToken          = refreshToken,
            RefreshTokenExpiresAt = refreshExpiry,
            AccessTokenExpiresAt  = expiresAt,
            EntityId              = entityId,
            FirstName             = firstName!,
            LastName              = lastName!,
            Role                  = role!
        });
    }

    public async Task<Result<AuthResult>> RefreshAsync(string pRefreshToken, CancellationToken pCancellationToken)
    {
        var stored = await _authRepository.GetRefreshTokenAsync(pRefreshToken, pCancellationToken);
        if (stored is null)
            return Result<AuthResult>.Failure("Token inválido.");

        if (stored.RevokedAt is not null)
            return Result<AuthResult>.Failure("Token revocado.");

        if (stored.ExpiresAt < DateTime.UtcNow)
            return Result<AuthResult>.Failure("Token expirado.");

        var credentials = await _authRepository.GetByAuthIdAsync(stored.AuthId, pCancellationToken);
        if (credentials is null || !credentials.IsActive)
            return Result<AuthResult>.Failure("Token inválido.");

        var (entityType, entityId, firstName, lastName, role) = await ResolveEntityAsync(stored.AuthId, pCancellationToken);
        if (entityType is null)
            return Result<AuthResult>.Failure("Token inválido.");

        await _authRepository.RevokeRefreshTokenAsync(pRefreshToken, pCancellationToken);

        var accessToken   = _tokenService.GenerateAccessToken(stored.AuthId, entityId, role!, entityType, firstName!, lastName!);
        var newRefresh    = _tokenService.GenerateRefreshToken();
        var expiresAt     = _tokenService.GetAccessTokenExpiry();
        var refreshExpiry = _tokenService.GetRefreshTokenExpiry();

        await _authRepository.SaveRefreshTokenAsync(stored.AuthId, newRefresh, refreshExpiry, pCancellationToken);

        return Result<AuthResult>.Success(new AuthResult
        {
            AccessToken           = accessToken,
            RefreshToken          = newRefresh,
            RefreshTokenExpiresAt = refreshExpiry,
            AccessTokenExpiresAt  = expiresAt,
            EntityId              = entityId,
            FirstName             = firstName!,
            LastName              = lastName!,
            Role                  = role!
        });
    }

    public async Task<Result<bool>> RevokeAsync(string pRefreshToken, CancellationToken pCancellationToken)
    {
        var stored = await _authRepository.GetRefreshTokenAsync(pRefreshToken, pCancellationToken);
        if (stored is null)
            return Result<bool>.Failure("Token inválido.");

        await _authRepository.RevokeRefreshTokenAsync(pRefreshToken, pCancellationToken);
        return Result<bool>.Success(true);
    }

    private async Task<(string? EntityType, int EntityId, string? FirstName, string? LastName, string? Role)>
        ResolveEntityAsync(int pAuthId, CancellationToken pCancellationToken)
    {
        var admin = await _adminRepository.GetByAuthIdAsync(pAuthId, pCancellationToken);
        if (admin is not null)
            return ("Admin", admin.AdminId, admin.FirstName, admin.LastName, admin.Role);

        var user = await _userRepository.GetByAuthIdAsync(pAuthId, pCancellationToken);
        if (user is not null)
            return ("User", user.UserId, user.FirstName, user.LastName, user.Role);

        return (null, 0, null, null, null);
    }
}
