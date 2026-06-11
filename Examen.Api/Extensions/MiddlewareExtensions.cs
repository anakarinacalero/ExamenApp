using Examen.Api.Middlewares;

namespace Examen.Api.Extensions;

public static class MiddlewareExtensions
{
    public static IApplicationBuilder UseGlobalExceptionHandler(this IApplicationBuilder pApp)
        => pApp.UseMiddleware<ExceptionHandlerMiddleware>();
}
