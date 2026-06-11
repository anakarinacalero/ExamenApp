using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Examen.Models.Entities;
using Examen.Services.Interfaces;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Examen.Services.Implementations;

public class TokenService : ITokenService
{
    private readonly JwtSettings _settings;

    public TokenService(IOptions<JwtSettings> pSettings)
    {
        _settings = pSettings.Value;
    }

    public string GenerateAccessToken(int pAuthId, int pEntityId, string pRole, string pEntityType, string pFirstName, string pLastName)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.SecretKey));
        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(
            [
                new Claim("auth_id",     pAuthId.ToString()),
                new Claim("entity_id",   pEntityId.ToString()),
                new Claim("entity_type", pEntityType),
                new Claim(ClaimTypes.Role, pRole),
                new Claim("first_name",  pFirstName),
                new Claim("last_name",   pLastName)
            ]),
            Expires = GetAccessTokenExpiry(),
            Issuer = _settings.Issuer,
            Audience = _settings.Audience,
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        };
        var handler = new JwtSecurityTokenHandler();
        return handler.WriteToken(handler.CreateToken(descriptor));
    }

    public string GenerateRefreshToken()
        => Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

    public DateTime GetAccessTokenExpiry()
        => DateTime.UtcNow.AddMinutes(_settings.AccessTokenMinutes);

    public DateTime GetRefreshTokenExpiry()
        => DateTime.UtcNow.AddDays(_settings.RefreshTokenDays);
}
