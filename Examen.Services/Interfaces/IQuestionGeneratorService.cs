using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Examen.Models.Entities;
using Examen.Models.Responses;
using Examen.Models.Results;

namespace Examen.Services.Interfaces
{
    public interface IQuestionGeneratorService
    {
        Task<Result<GenerateQuestionsResult>> GenerateQuestionsAsync(IEnumerable<int>? pCompetencyIds, CancellationToken pCancellationToken);
        Task<Result<IEnumerable<QuestionModel>>> GetAllQuestionsAsync(CancellationToken pCancellationToken);
        Task<Result<bool>> UpdateQuestionTextAsync(int pCompetencyId, string pQuestionText, CancellationToken pCancellationToken);
    }
}
