using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Examen.Models.Responses;
using Examen.Models.Results;

namespace Examen.Services.Interfaces
{
    public interface IResultService
    {
        Task<Result<SessionResult>> GetResultadoAsync(int pSessionId, CancellationToken pCancellationToken);
        

        Task<Result<IEnumerable<AnswerEvaluationResult>>> EvaluateAndSaveAsync(int pSessionId,IEnumerable<(int CompetencyId, string AnswerText)> pAnswers,
            CancellationToken pCancellationToken);
        Task<Result<IEnumerable<UserExamSummaryResult>>> GetAllUserExamSummariesAsync(CancellationToken pCancellationToken);
        Task<Result<IEnumerable<SessionResult>>> GetUserSessionsAsync(int pUserId, CancellationToken pCancellationToken);
    }
}
