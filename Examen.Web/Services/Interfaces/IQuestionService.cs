using Examen.Models.Entities;
using Examen.Models.Responses;

namespace Examen.Web.Services.Interfaces
{
    public interface IQuestionService
    {
        
        Task<GenerateQuestionsResult?> GenerateAllQuestionsAsync(CancellationToken pCancellationToken = default);
        Task<GenerateQuestionsResult?> GenerateSelectedQuestionsAsync(IEnumerable<int> pCompetencyIds, CancellationToken pCancellationToken = default);
        Task<IEnumerable<QuestionModel>?> GetAllQuestionsAsync(CancellationToken pCancellationToken = default);
    }
}
