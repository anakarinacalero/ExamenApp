using System.Security.Claims;
using System.Text.Json;
using Blazored.LocalStorage;
using Examen.Models.Responses;
using Microsoft.AspNetCore.Components.Authorization;

namespace Examen.Web.Configuration;

public class ExamenAuthStateProvider : AuthenticationStateProvider
{
    private readonly ILocalStorageService _localStorage;
    private readonly TokenStore _tokenStore;
    private const string AccessTokenKey = "accessToken";

    public ExamenAuthStateProvider(ILocalStorageService pLocalStorage, TokenStore pTokenStore)
    {
        _localStorage = pLocalStorage;
        _tokenStore   = pTokenStore;
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var token = await _localStorage.GetItemAsync<string>(AccessTokenKey);
        if (string.IsNullOrWhiteSpace(token))
            return Anonymous();

        _tokenStore.AccessToken = token;

        var claims   = ParseClaimsFromJwt(token);
        var identity = new ClaimsIdentity(claims, "jwt", null, "role");
        return new AuthenticationState(new ClaimsPrincipal(identity));
    }

    public async Task MarkUserAsAuthenticatedAsync(AuthResult pAuthResult)
    {
        await _localStorage.SetItemAsync(AccessTokenKey, pAuthResult.AccessToken);
        _tokenStore.AccessToken = pAuthResult.AccessToken;

        var claims   = ParseClaimsFromJwt(pAuthResult.AccessToken);
        var identity = new ClaimsIdentity(claims, "jwt", null, "role");
        NotifyAuthenticationStateChanged(
            Task.FromResult(new AuthenticationState(new ClaimsPrincipal(identity))));
    }

    public async Task MarkUserAsLoggedOutAsync()
    {
        await _localStorage.RemoveItemAsync(AccessTokenKey);
        _tokenStore.AccessToken = null;
        NotifyAuthenticationStateChanged(Task.FromResult(Anonymous()));
    }

    public async Task<AuthResult?> GetStoredAuthResultAsync()
    {
        var token = await _localStorage.GetItemAsync<string>(AccessTokenKey);
        if (string.IsNullOrWhiteSpace(token))
            return null;

        var claims = ParseClaimsFromJwt(token).ToDictionary(c => c.Type, c => c.Value);

        return new AuthResult
        {
            AccessToken          = token,
            EntityId             = int.TryParse(claims.GetValueOrDefault("entity_id"), out var id) ? id : 0,
            FirstName            = claims.GetValueOrDefault("first_name") ?? string.Empty,
            LastName             = claims.GetValueOrDefault("last_name") ?? string.Empty,
            Role                 = claims.GetValueOrDefault("role") ?? string.Empty,
            AccessTokenExpiresAt = claims.TryGetValue("exp", out var exp) && long.TryParse(exp, out var expLong)
                                   ? DateTimeOffset.FromUnixTimeSeconds(expLong).UtcDateTime
                                   : default
        };
    }

    private static AuthenticationState Anonymous()
        => new(new ClaimsPrincipal(new ClaimsIdentity()));

    private static IEnumerable<Claim> ParseClaimsFromJwt(string pJwt)
    {
        var payload   = pJwt.Split('.')[1];
        var jsonBytes = ParseBase64WithoutPadding(payload);
        var kvp       = JsonSerializer.Deserialize<Dictionary<string, object>>(jsonBytes);
        return kvp?.Select(k => new Claim(k.Key, k.Value.ToString()!)) ?? [];
    }

    private static byte[] ParseBase64WithoutPadding(string pBase64)
    {
        pBase64 = pBase64.Replace('-', '+').Replace('_', '/');
        return (pBase64.Length % 4) switch
        {
            2 => Convert.FromBase64String(pBase64 + "=="),
            3 => Convert.FromBase64String(pBase64 + "="),
            _ => Convert.FromBase64String(pBase64)
        };
    }
}
