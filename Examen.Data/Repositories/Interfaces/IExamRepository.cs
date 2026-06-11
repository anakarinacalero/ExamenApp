using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Examen.Models.Requests;
using Examen.Models.Responses;
using Examen.Models.Results;
using Examene.Models.Entities;

namespace Examen.Data.Repositories.Interfaces
{
    public interface IExamRepository
    {
        Task<IEnumerable<QuestionForExamResult>> GetRandomQuestionsAsync(int pCantidad, CancellationToken pCancellationToken);
        Task<int> GetNumberOfQuestions(CancellationToken pCancellationToken);
        Task<int> CreateSessionAsync(int pUserId, CancellationToken pCancellationToken);

        Task SaveSessionQuestionsAsync(int pSessionId, IEnumerable<int> pCompetencyIds, CancellationToken pCancellationToken);
        Task<ExamSessionModel?> GetSessionAsync(int pSessionId, CancellationToken pCancellationToken);
        Task<IEnumerable<int>> GetSessionCompetencyIdsAsync(int pSessionId, CancellationToken pCancellationToken);
        Task<IEnumerable<int>> GetAnsweredCompetencyIdsAsync(int pSessionId, CancellationToken pCancellationToken);
        Task<int?> GetLatestPendingSessionIdAsync(int pUserId, CancellationToken pCancellationToken);
        Task<IEnumerable<QuestionForExamResult>> GetSessionQuestionsAsync(int pSessionId, CancellationToken pCancellationToken);
    }
}
