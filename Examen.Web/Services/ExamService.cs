using System.Net.Http.Json;
using Examen.Models.Requests;
using Examen.Models.Responses;
using Examen.Web.Services.Interfaces;
using static System.Net.WebRequestMethods;

namespace Examen.Web.Services
{
    public class ExamService : IExamService
    {
        private readonly HttpClient _httpClient;

        public ExamService(HttpClient pHttpClient)
        {
            _httpClient = pHttpClient;
        }
        public async Task<StartExamResult?> StartExamAsync(int pUserId, int pCantidad, CancellationToken pCancellationToken = default)
        {
            var response = await _httpClient.PostAsJsonAsync("api/exam/start", new { userId = pUserId, cantidad = pCantidad }, pCancellationToken);
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<StartExamResult>(cancellationToken: pCancellationToken);

        }

        public async Task<List<AnswerEvaluationResult>?> SubmitBatchAsync(int pSessionId, IEnumerable<SubmitAnswerRequest> pAnswers, CancellationToken pCancellationToken = default)
        {
            var response = await _httpClient.PostAsJsonAsync($"api/exam/{pSessionId}/submit", pAnswers, pCancellationToken);
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<List<AnswerEvaluationResult>>(cancellationToken: pCancellationToken);
        }

        public async Task<StartExamResult?> GetPendingSessionAsync(CancellationToken pCancellationToken = default)
        {
            var response = await _httpClient.GetAsync("api/exam/session/pending", pCancellationToken);
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<StartExamResult>(cancellationToken: pCancellationToken);
        }
    }
}
