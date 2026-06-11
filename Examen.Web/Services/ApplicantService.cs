using System.Net.Http.Json;
using Examen.Models.Requests;
using Examen.Models.Responses;
using Examen.Web.Services.Interfaces;

namespace Examen.Web.Services;

public class ApplicantService : IApplicantService
{
    private readonly HttpClient _httpClient;

    public ApplicantService(HttpClient pHttpClient)
    {
        _httpClient = pHttpClient;
    }

    public async Task<AuthResult?> RegisterApplicantAsync(RegisterUserRequest pRequest, CancellationToken pCancellationToken = default)
    {
        var response = await _httpClient.PostAsJsonAsync("api/user/register", pRequest, pCancellationToken);
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<AuthResult>(cancellationToken: pCancellationToken);
    }
}
