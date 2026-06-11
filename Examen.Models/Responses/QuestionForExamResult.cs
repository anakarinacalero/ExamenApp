namespace Examen.Models.Responses;

public class QuestionForExamResult
{
    public int CompetencyId { get; set; }
    public string Skill { get; set; } = string.Empty;
    public string CompetencyLevel { get; set; } = string.Empty;
    public string QuestionText { get; set; } = string.Empty;
}
