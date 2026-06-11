namespace Examen.Models.Entities;

public class CompetencyModel
{
    public int CompetencyId { get; set; }

    

    public string Skill { get; set; } = string.Empty;

    public string CompetencyLevel { get; set; } = string.Empty;

    public string JobPosition { get; set; } = string.Empty;
    public string? QuestionText { get; set; }
    public DateTime? GeneratedAt { get; set; }
}
