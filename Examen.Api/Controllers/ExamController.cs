using System.Security.Claims;
using Examen.Models.Requests;
using Examen.Models.Responses;
using Examen.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Examen.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExamController : ControllerBase
{
    private readonly IExamService _examService;

    public ExamController(IExamService pExamService)
    {
        _examService = pExamService;
    }

    [HttpPost("start")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> StartExam([FromBody] StartExamRequest pRequest, CancellationToken pCancellationToken)
    {
        var result = await _examService.StartExamAsync(pRequest, pCancellationToken);
        if (!result.IsSuccess)
            return BadRequest(new ErrorResponse
            {
                Error      = result.Error ?? string.Empty,
                StatusCode = StatusCodes.Status400BadRequest,
                TraceId    = HttpContext.TraceIdentifier
            });

        return Ok(result.Data);
    }

    [HttpGet("session/pending")]
    [Authorize]
    public async Task<IActionResult> GetPendingSession(CancellationToken pCancellationToken)
    {
        var entityId = int.Parse(User.FindFirst("entity_id")!.Value);
        var result = await _examService.GetPendingSessionAsync(entityId, pCancellationToken);
        if (!result.IsSuccess)
            return NotFound(new ErrorResponse
            {
                Error      = result.Error ?? string.Empty,
                StatusCode = StatusCodes.Status404NotFound,
                TraceId    = HttpContext.TraceIdentifier
            });
        return Ok(result.Data);
    }

    [HttpPost("{sessionId:int}/submit")]
    public async Task<IActionResult> SubmitBatch([FromRoute] int sessionId, [FromBody] IEnumerable<SubmitAnswerRequest> pAnswers, CancellationToken pCancellationToken)
    {
        var answers = pAnswers.Select(r => (r.CompetencyId, r.AnswerText));
        var result = await _examService.SubmitBatchAsync(sessionId, answers, pCancellationToken);
        if (!result.IsSuccess)
            return BadRequest(new ErrorResponse
            {
                Error      = result.Error ?? string.Empty,
                StatusCode = StatusCodes.Status400BadRequest,
                TraceId    = HttpContext.TraceIdentifier
            });

        return Ok(result.Data);
    }
}
