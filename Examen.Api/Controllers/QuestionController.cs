using Examen.Models.Requests;
using Examen.Models.Responses;
using Examen.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Examen.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QuestionController : Controller
{
    private readonly IQuestionGeneratorService _questionGeneratorService;

    public QuestionController(IQuestionGeneratorService pService)
    {
        _questionGeneratorService = pService;
    }

    [HttpPost("generate-selected")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GenerateSelectedAsync([FromBody] int[] pCompetencyIds, CancellationToken pCancellationToken)
    {
        var result = await _questionGeneratorService.GenerateQuestionsAsync(pCompetencyIds, pCancellationToken);
        if (!result.IsSuccess)
            return BadRequest(new ErrorResponse
            {
                Error      = result.Error ?? string.Empty,
                StatusCode = StatusCodes.Status400BadRequest,
                TraceId    = HttpContext.TraceIdentifier
            });

        return Ok(result.Data);
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAll(CancellationToken pCancellationToken)
    {
        var result = await _questionGeneratorService.GetAllQuestionsAsync(pCancellationToken);
        if (!result.IsSuccess)
            return BadRequest(new ErrorResponse
            {
                Error      = result.Error ?? string.Empty,
                StatusCode = StatusCodes.Status400BadRequest,
                TraceId    = HttpContext.TraceIdentifier
            });

        return Ok(result.Data);
    }

    [HttpPost("generate-all")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GenerateAllAsync(CancellationToken pCancellationToken)
    {
        var result = await _questionGeneratorService.GenerateQuestionsAsync(null, pCancellationToken);
        if (!result.IsSuccess)
            return BadRequest(new ErrorResponse
            {
                Error      = result.Error ?? string.Empty,
                StatusCode = StatusCodes.Status400BadRequest,
                TraceId    = HttpContext.TraceIdentifier
            });

        return Ok(result.Data);
    }

    [HttpPut("{pCompetencyId}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateQuestionTextAsync(int pCompetencyId, [FromBody] UpdateQuestionTextRequest pRequest, CancellationToken pCancellationToken)
    {
        var result = await _questionGeneratorService.UpdateQuestionTextAsync(pCompetencyId, pRequest.QuestionText, pCancellationToken);
        if (!result.IsSuccess)
            return NotFound(new ErrorResponse
            {
                Error      = result.Error ?? string.Empty,
                StatusCode = StatusCodes.Status404NotFound,
                TraceId    = HttpContext.TraceIdentifier
            });

        return NoContent();
    }
}
