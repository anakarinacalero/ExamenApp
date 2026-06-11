using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Examen.Models.Entities;

namespace Examen.Data.Repositories.Interfaces
{
    public interface ICompetencyRepository
    {
        Task<IEnumerable<CompetencyModel>> GetAllCompetenciesAsync(CancellationToken pCancellationToken);
        Task<IEnumerable<CompetencyModel>> GetCompetenciesByIds(IEnumerable<int> pCompetencyIds, CancellationToken pCancellationToken);

    }
}
