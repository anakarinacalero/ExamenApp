namespace Examen.Models.Responses;

public sealed class ErrorResponse
{
    public string Error { get; init; } = string.Empty;
    public int StatusCode { get; init; }
    public string TraceId { get; init; } = string.Empty;
}
