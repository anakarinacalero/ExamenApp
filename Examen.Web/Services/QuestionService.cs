using System.Net.Http.Json;
using Examen.Models.Entities;
using Examen.Models.Responses;
using Examen.Web.Services.Interfaces;

namespace Examen.Web.Services
{
    public class QuestionService : IQuestionService
    {
        private readonly HttpClient _httpClient;

        public QuestionService(HttpClient pHttpClient)
        {
            _httpClient = pHttpClient;
        }
        public async Task<GenerateQuestionsResult?> GenerateAllQuestionsAsync(CancellationToken pCancellationToken = default)
        {
            var response = await _httpClient.PostAsync("api/question/generate-all",null,pCancellationToken);
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<GenerateQuestionsResult>(cancellationToken: pCancellationToken);
        }

        public async Task<GenerateQuestionsResult?> GenerateSelectedQuestionsAsync(IEnumerable<int> pCompetencyIds, CancellationToken pCancellationToken = default)
        {
            var response = await _httpClient.PostAsJsonAsync("api/question/generate-selected", pCompetencyIds, pCancellationToken);
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<GenerateQuestionsResult>(cancellationToken: pCancellationToken);
        }

        public async Task<IEnumerable<QuestionModel>?> GetAllQuestionsAsync(CancellationToken pCancellationToken = default)
        {
            var response = await _httpClient.GetAsync("api/question", pCancellationToken);
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<IEnumerable<QuestionModel>>(cancellationToken: pCancellationToken);
        }
    }
}
