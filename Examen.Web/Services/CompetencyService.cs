using Examen.Models.Entities;
using Examen.Web.Services.Interfaces;
using System.Net.Http.Json;


namespace Examen.Web.Services
{
    public class CompetencyService: ICompetencyService
    {
        private readonly HttpClient _httpClient;

        public CompetencyService(HttpClient pHttpClient)
        {
            _httpClient = pHttpClient;
        }
        public async Task<List<CompetencyModel>> GetCompetenciesAsync(CancellationToken pCancellationToken)
        {
            var response = await _httpClient.GetFromJsonAsync<List<CompetencyModel>>("api/competency", pCancellationToken);
            return response ?? [];
        }
    }
}
