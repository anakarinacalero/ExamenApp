namespace Examen.Models.Responses;

public class UserExamSummaryResult
{
    public int UserId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public int? SesionId { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public decimal? TotalScore { get; set; }
    public string? GlobalLevel { get; set; }
    public bool? Passed { get; set; }
    public int? TotalDurationSeconds { get; set; }
}
