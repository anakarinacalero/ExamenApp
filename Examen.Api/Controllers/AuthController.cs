using Examen.Models.Requests;
using Examen.Models.Responses;
using Examen.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Examen.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private const string RefreshTokenCookie = "refresh_token";

    private readonly IAuthService _authService;

    public AuthController(IAuthService pAuthService)
    {
        _authService = pAuthService;
    }

    [HttpPost("login")]
    [EnableRateLimiting("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest pRequest, CancellationToken pCancellationToken)
    {
        var result = await _authService.LoginAsync(pRequest, pCancellationToken);
        if (!result.IsSuccess)
            return Unauthorized(new ErrorResponse
            {
                Error      = result.Error ?? string.Empty,
                StatusCode = StatusCodes.Status401Unauthorized,
                TraceId    = HttpContext.TraceIdentifier
            });

        Response.Cookies.Append(RefreshTokenCookie, result.Data!.RefreshToken,
            BuildCookieOptions(result.Data.RefreshTokenExpiresAt));

        return Ok(result.Data);
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh(CancellationToken pCancellationToken)
    {
        var cookieToken = Request.Cookies[RefreshTokenCookie];
        if (string.IsNullOrWhiteSpace(cookieToken))
            return Unauthorized(new ErrorResponse
            {
                Error      = "Token no encontrado.",
                StatusCode = StatusCodes.Status401Unauthorized,
                TraceId    = HttpContext.TraceIdentifier
            });

        var result = await _authService.RefreshAsync(cookieToken, pCancellationToken);
        if (!result.IsSuccess)
            return Unauthorized(new ErrorResponse
            {
                Error      = result.Error ?? string.Empty,
                StatusCode = StatusCodes.Status401Unauthorized,
                TraceId    = HttpContext.TraceIdentifier
            });

        Response.Cookies.Append(RefreshTokenCookie, result.Data!.RefreshToken,
            BuildCookieOptions(result.Data.RefreshTokenExpiresAt));

        return Ok(result.Data);
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout(CancellationToken pCancellationToken)
    {
        var cookieToken = Request.Cookies[RefreshTokenCookie];
        if (!string.IsNullOrWhiteSpace(cookieToken))
            await _authService.RevokeAsync(cookieToken, pCancellationToken);

        Response.Cookies.Delete(RefreshTokenCookie, new CookieOptions
        {
            HttpOnly = true,
            Secure   = true,
            SameSite = SameSiteMode.Lax,
            Path     = "/api/auth"
        });

        return NoContent();
    }

    private static CookieOptions BuildCookieOptions(DateTime pExpires) => new()
    {
        HttpOnly = true,
        Secure   = true,
        SameSite = SameSiteMode.Lax,
        Expires  = pExpires,
        Path     = "/api/auth"
    };
}
