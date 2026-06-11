using Examen.Models.Entities;

namespace Examen.Web.Services.Interfaces
{
    public interface ICompetencyService
    {
        Task<List<CompetencyModel>> GetCompetenciesAsync(CancellationToken pCancellationToken = default);

    }
}
