namespace Examen.Models.Entities;

public class AdminModel
{
    public int AdminId { get; set; }
    public int AuthId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }
    public string JobPosition { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string? PhotoUrl { get; set; }
}
