using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Examen.Models.Entities;

namespace Examen.Data.Repositories.Interfaces
{
    public interface IQuestionRepository
    {
        Task UpsertAsync(QuestionModel pQuestion, CancellationToken pCancellationToken);
        Task<IEnumerable<QuestionModel>> GetAllAsync(CancellationToken pCancellationToken);
        Task<int> UpdateQuestionTextAsync(int pCompetencyId, string pQuestionText, CancellationToken pCancellationToken);
    }
}
