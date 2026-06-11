using System.Text.Json;
using Examen.Models.Responses;

namespace Examen.Api.Middlewares;

public sealed class ExceptionHandlerMiddleware(
    RequestDelegate pNext,
    ILogger<ExceptionHandlerMiddleware> pLogger)
{
    private readonly RequestDelegate _next = pNext;
    private readonly ILogger<ExceptionHandlerMiddleware> _logger = pLogger;

    public async Task InvokeAsync(HttpContext pContext)
    {
        try
        {
            await _next(pContext);
        }
        catch (OperationCanceledException) when (pContext.RequestAborted.IsCancellationRequested)
        {
            _logger.LogWarning("Request cancelled: {Method} {Path}",
                pContext.Request.Method, pContext.Request.Path);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception for {Method} {Path}",
                pContext.Request.Method, pContext.Request.Path);

            await WriteErrorResponseAsync(pContext);
        }
    }

    private static async Task WriteErrorResponseAsync(HttpContext pContext)
    {
        pContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
        pContext.Response.ContentType = "application/json";

        var errorResponse = new ErrorResponse
        {
            Error = "Ocurrió un error interno. Contacte al administrador.",
            StatusCode = StatusCodes.Status500InternalServerError,
            TraceId = pContext.TraceIdentifier
        };

        await JsonSerializer.SerializeAsync(pContext.Response.Body, errorResponse);
    }
}
