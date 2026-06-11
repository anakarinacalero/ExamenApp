using System.Net.Http.Json;
using Examen.Models.Responses;
using Examen.Web.Pages.Admin;
using Examen.Web.Services.Interfaces;

namespace Examen.Web.Services;

public class ResultService : IResultService
{
    private readonly HttpClient _httpClient;

    public ResultService(HttpClient pHttpClient)
    {
        _httpClient = pHttpClient;
    }

    public async Task<SessionResult?> GetResultAsync(int pSesionId, CancellationToken pCancellationToken = default)
    {
        return await _httpClient.GetFromJsonAsync<SessionResult>($"api/resultado/{pSesionId}", pCancellationToken);
    }

    public async Task<IEnumerable<UserExamSummaryResult>?> GetUsersAsync(CancellationToken pCancellationToken = default)
    {
        var response = await _httpClient.GetAsync("api/result/users", pCancellationToken);
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<IEnumerable<UserExamSummaryResult>>(cancellationToken:pCancellationToken);
    }

    public async Task<IEnumerable<SessionResult>?> GetUserSessionsAsync(int pUserId, CancellationToken pCancellationToken = default)
    {
        var response = await _httpClient.GetAsync($"api/result/user/{pUserId}", pCancellationToken);
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<IEnumerable<SessionResult>>(cancellationToken: pCancellationToken);
    }
}
