
namespace Examen.Models.Entities;
public class QuestionModel
{
    public int CompetencyId { get; set; }

    public string QuestionText { get; set; } = string.Empty;

    public DateTime GeneratedAt { get; set; }

    public string ModelUsed { get; set; } = string.Empty;
}
