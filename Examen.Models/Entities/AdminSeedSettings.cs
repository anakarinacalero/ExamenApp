namespace Examen.Models.Entities;

public class AdminSeedSettings
{
    public string Email       { get; set; } = string.Empty;
    public string Password    { get; set; } = string.Empty;
    public string FirstName   { get; set; } = string.Empty;
    public string LastName    { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }
    public string JobPosition { get; set; } = string.Empty;
}
