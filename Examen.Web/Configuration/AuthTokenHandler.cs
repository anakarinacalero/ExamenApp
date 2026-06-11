using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Examen.Models.Responses;
using Microsoft.AspNetCore.Components.WebAssembly.Http;

namespace Examen.Web.Configuration;

public class AuthTokenHandler : DelegatingHandler
{
    private readonly TokenStore _tokenStore;
    private readonly ExamenAuthStateProvider _authStateProvider;

    public AuthTokenHandler(TokenStore pTokenStore, ExamenAuthStateProvider pAuthStateProvider)
    {
        _tokenStore        = pTokenStore;
        _authStateProvider = pAuthStateProvider;
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage pRequest, CancellationToken pCancellationToken)
    {
        var (bodyBytes, contentType) = await BufferContentAsync(pRequest, pCancellationToken);

        if (!string.IsNullOrWhiteSpace(_tokenStore.AccessToken))
            pRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _tokenStore.AccessToken);

        var response = await base.SendAsync(pRequest, pCancellationToken);

        if (response.StatusCode != HttpStatusCode.Unauthorized || pRequest.RequestUri is null)
            return response;

        var refreshed = await TryRefreshAsync(pRequest.RequestUri, pCancellationToken);
        if (!refreshed)
            return response;

        var retry = CloneRequest(pRequest, bodyBytes, contentType);
        retry.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _tokenStore.AccessToken);
        return await base.SendAsync(retry, pCancellationToken);
    }

    private async Task<bool> TryRefreshAsync(Uri pOriginalUri, CancellationToken pCancellationToken)
    {
        var baseUri        = new Uri($"{pOriginalUri.Scheme}://{pOriginalUri.Host}:{pOriginalUri.Port}");
        var refreshRequest = new HttpRequestMessage(HttpMethod.Post, new Uri(baseUri, "/api/auth/refresh"));
        refreshRequest.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);

        var refreshResponse = await base.SendAsync(refreshRequest, pCancellationToken);
        if (!refreshResponse.IsSuccessStatusCode)
        {
            await _authStateProvider.MarkUserAsLoggedOutAsync();
            return false;
        }

        var authResult = await refreshResponse.Content
            .ReadFromJsonAsync<AuthResult>(cancellationToken: pCancellationToken);

        if (authResult is null)
        {
            await _authStateProvider.MarkUserAsLoggedOutAsync();
            return false;
        }

        await _authStateProvider.MarkUserAsAuthenticatedAsync(authResult);
        return true;
    }

    private static async Task<(byte[]? Body, string? ContentType)> BufferContentAsync(
        HttpRequestMessage pRequest, CancellationToken pCancellationToken)
    {
        if (pRequest.Content is null)
            return (null, null);

        var bytes       = await pRequest.Content.ReadAsByteArrayAsync(pCancellationToken);
        var contentType = pRequest.Content.Headers.ContentType?.ToString();
        return (bytes, contentType);
    }

    private static HttpRequestMessage CloneRequest(
        HttpRequestMessage pOriginal, byte[]? pBodyBytes, string? pContentType)
    {
        var clone = new HttpRequestMessage(pOriginal.Method, pOriginal.RequestUri);

        foreach (var header in pOriginal.Headers)
            clone.Headers.TryAddWithoutValidation(header.Key, header.Value);

        if (pBodyBytes is { Length: > 0 })
        {
            clone.Content = new ByteArrayContent(pBodyBytes);
            if (!string.IsNullOrEmpty(pContentType))
                clone.Content.Headers.TryAddWithoutValidation("Content-Type", pContentType);
        }

        return clone;
    }
}
