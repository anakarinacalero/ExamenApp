
using Examen.Data.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Examen.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CompetencyController : ControllerBase
{
    private readonly ICompetencyRepository _repository;

    public CompetencyController(ICompetencyRepository pRepository)
    {
        _repository = pRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllAsync(CancellationToken pCancellationToken)
    {
        var competencies = await _repository.GetAllCompetenciesAsync(pCancellationToken);
        return Ok(competencies);
    }
}
