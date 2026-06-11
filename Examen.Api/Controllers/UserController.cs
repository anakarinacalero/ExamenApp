using Examen.Models.Requests;
using Examen.Models.Responses;
using Examen.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Examen.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService pUserService)
    {
        _userService = pUserService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterUserRequest pRequest, CancellationToken pCancellationToken)
    {
        var result = await _userService.RegisterAsync(pRequest, pCancellationToken);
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
