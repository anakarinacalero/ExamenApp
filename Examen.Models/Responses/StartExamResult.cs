namespace Examen.Models.Responses;

public class StartExamResult
{
    public int SessionId { get; set; }
    public IEnumerable<QuestionForExamResult> Questions { get; set; } = [];
}
