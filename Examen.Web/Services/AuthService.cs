using System.Net.Http.Json;
using Examen.Models.Requests;
using Examen.Models.Responses;
using Examen.Web.Services.Interfaces;
using Microsoft.AspNetCore.Components.WebAssembly.Http;

namespace Examen.Web.Services;

public class AuthService : IAuthService
{
    private readonly HttpClient _httpClient;

    public AuthService(HttpClient pHttpClient)
    {
        _httpClient = pHttpClient;
    }

    public async Task<AuthResult?> LoginAsync(LoginRequest pRequest, CancellationToken pCancellationToken = default)
    {
        var req = new HttpRequestMessage(HttpMethod.Post, "api/auth/login")
            { Content = JsonContent.Create(pRequest) };
        req.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);

        var response = await _httpClient.SendAsync(req, pCancellationToken);
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<AuthResult>(cancellationToken: pCancellationToken);
    }

    public async Task<AuthResult?> RegisterAsync(RegisterUserRequest pRequest, CancellationToken pCancellationToken = default)
    {
        var req = new HttpRequestMessage(HttpMethod.Post, "api/auth/register")
            { Content = JsonContent.Create(pRequest) };
        req.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);

        var response = await _httpClient.SendAsync(req, pCancellationToken);
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<AuthResult>(cancellationToken: pCancellationToken);
    }

    public async Task<AuthResult?> RefreshAsync(CancellationToken pCancellationToken = default)
    {
        var req = new HttpRequestMessage(HttpMethod.Post, "api/auth/refresh");
        req.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);

        var response = await _httpClient.SendAsync(req, pCancellationToken);
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<AuthResult>(cancellationToken: pCancellationToken);
    }

    public async Task LogoutAsync(CancellationToken pCancellationToken = default)
    {
        var req = new HttpRequestMessage(HttpMethod.Post, "api/auth/logout");
        req.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);
        await _httpClient.SendAsync(req, pCancellationToken);
    }
}
