namespace Examen.Models.Responses;

public class AnswerEvaluationResult
{
    public int CompetencyId { get; set; }
    public string Skill { get; set; } = string.Empty;
    public string QuestionText { get; set; } = string.Empty;
    public string AnswerText { get; set; } = string.Empty;
    public decimal Score { get; set; }
    public string ExpertiseLevel { get; set; } = string.Empty;
    public string Comments { get; set; } = string.Empty;
}
