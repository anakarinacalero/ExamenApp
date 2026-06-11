namespace Examen.Services.Interfaces;

public interface ITokenService
{
    string GenerateAccessToken(int pAuthId, int pEntityId, string pRole, string pEntityType, string pFirstName, string pLastName);
    string GenerateRefreshToken();
    DateTime GetAccessTokenExpiry();
    DateTime GetRefreshTokenExpiry();
}
