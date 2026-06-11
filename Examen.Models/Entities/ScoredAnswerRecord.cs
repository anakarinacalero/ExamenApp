namespace Examen.Models.Entities;

public record ScoredAnswerRecord(
    int SessionId,
    int CompetencyId,
    string AnswerText,
    decimal Score,
    string ExpertiseLevel,
    string Comments);
