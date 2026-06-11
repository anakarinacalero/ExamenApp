using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Examen.Models.Entities;
using Examen.Models.Responses;

namespace Examen.Data.Repositories.Interfaces
{
    public interface IResultRepository
    {
        Task SaveAsync(SesionResultadoModel pResultado, CancellationToken pCancellationToken);
        Task<SesionResultadoModel?> GetBySesionAsync(int pSesionId, CancellationToken pCancellationToken);
        Task<decimal> GetWeightedAverageAsync(int pSesionId, CancellationToken pCancellationToken);
        Task<QuestionForExamResult?> GetQuestionAsync(int pCompetencyId, CancellationToken pCancellationToken);
        Task SaveAnswersBatchAsync(IEnumerable<ScoredAnswerRecord> pAnswers, CancellationToken pCancellationToken);
        Task CompleteSessionAsync(int pSessionId, CancellationToken pCancellationToken);
        Task<IEnumerable<UserExamSummaryResult>> GetAllUserExamSummariesAsync(CancellationToken pCancellationToken);
        Task<IEnumerable<SesionResultadoModel>> GetByUserAsync(int pUserId, CancellationToken pCancellationToken);
    }
}
