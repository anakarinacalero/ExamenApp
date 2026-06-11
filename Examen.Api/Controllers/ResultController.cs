using Examen.Models.Responses;
using Examen.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Examen.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ResultController : ControllerBase
{
    private readonly IResultService _resultService;

    public ResultController(IResultService pResultService)
    {
        _resultService = pResultService;
    }

    [HttpGet("{sessionId}")]
    public async Task<IActionResult> GetSessionResult([FromRoute] int sessionId, CancellationToken pCancellationToken)
    {
        var result = await _resultService.GetResultadoAsync(sessionId, pCancellationToken);
        if (!result.IsSuccess)
            return BadRequest(new ErrorResponse
            {
                Error      = result.Error ?? string.Empty,
                StatusCode = StatusCodes.Status400BadRequest,
                TraceId    = HttpContext.TraceIdentifier
            });

        return Ok(result.Data);
    }

    [HttpGet("users")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetUserExamSummaries(CancellationToken pCancellationToken)
    {
        var result = await _resultService.GetAllUserExamSummariesAsync(pCancellationToken);
        if (!result.IsSuccess)
            return BadRequest(new ErrorResponse
            {
                Error      = result.Error ?? string.Empty,
                StatusCode = StatusCodes.Status400BadRequest,
                TraceId    = HttpContext.TraceIdentifier
            });

        return Ok(result.Data);
    }

    [HttpGet("user/{userId:int}")]
    [Authorize]
    public async Task<IActionResult> GetUserSessions([FromRoute] int userId, CancellationToken pCancellationToken)
    {
        var result = await _resultService.GetUserSessionsAsync(userId, pCancellationToken);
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
