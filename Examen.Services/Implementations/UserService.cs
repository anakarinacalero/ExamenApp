using Examen.Data.Repositories.Interfaces;
using Examen.Models.Requests;
using Examen.Models.Responses;
using Examen.Models.Results;
using Examen.Services.Helpers;
using Examen.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace Examen.Services.Implementations;

public class UserService : IUserService
{
    private readonly IAuthRepository _authRepository;
    private readonly IUserRepository _userRepository;
    private readonly ITokenService _tokenService;
    private readonly ILogger<UserService> _logger;

    public UserService(
        IAuthRepository pAuthRepository,
        IUserRepository pUserRepository,
        ITokenService pTokenService,
        ILogger<UserService> pLogger)
    {
        _authRepository = pAuthRepository;
        _userRepository = pUserRepository;
        _tokenService   = pTokenService;
        _logger         = pLogger;
    }

    public async Task<Result<AuthResult>> RegisterAsync(RegisterUserRequest pRequest, CancellationToken pCancellationToken)
    {
        var existing = await _authRepository.GetByEmailAsync(pRequest.Email, pCancellationToken);
        if (existing is not null)
            return Result<AuthResult>.Failure("El email ya está registrado.");

        var passwordHash  = PasswordHelper.Hash(pRequest.Password);
        var authId        = await _authRepository.CreateAsync(pRequest.Email, passwordHash, pCancellationToken);
        var userId        = await _userRepository.CreateAsync(pRequest.FirstName, pRequest.LastName, authId, "Postulante", pRequest.PhotoUrl, pCancellationToken);

        var accessToken   = _tokenService.GenerateAccessToken(authId, userId, "Postulante", "User", pRequest.FirstName, pRequest.LastName);
        var refreshToken  = _tokenService.GenerateRefreshToken();
        var expiresAt     = _tokenService.GetAccessTokenExpiry();
        var refreshExpiry = _tokenService.GetRefreshTokenExpiry();

        await _authRepository.SaveRefreshTokenAsync(authId, refreshToken, refreshExpiry, pCancellationToken);
        await _authRepository.UpdateLastLoginAsync(authId, pCancellationToken);

        _logger.LogInformation("User {UserId} registered with auth {AuthId}.", userId, authId);

        return Result<AuthResult>.Success(new AuthResult
        {
            AccessToken          = accessToken,
            RefreshToken         = refreshToken,
            AccessTokenExpiresAt = expiresAt,
            EntityId             = userId,
            FirstName            = pRequest.FirstName,
            LastName             = pRequest.LastName,
            Role                 = "Postulante"
        });
    }
}
