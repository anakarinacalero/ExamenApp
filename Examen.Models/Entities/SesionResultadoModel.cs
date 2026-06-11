namespace Examen.Models.Entities;

public class SesionResultadoModel
{
    
    public int SesionId { get; set; }
    public int UserId { get; set; }
    public decimal TotalScore { get; set; }
    public string GlobalLevel { get; set; } = string.Empty;
    public bool Passed { get; set; }
    public int TotalDurationSeconds { get; set; }
    public string? SkillComment { get; set; }
}
