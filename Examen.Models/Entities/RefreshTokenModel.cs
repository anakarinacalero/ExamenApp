namespace Examen.Models.Entities;

public class RefreshTokenModel
{
    public int TokenId { get; set; }
    public int AuthId { get; set; }
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public DateTime? RevokedAt { get; set; }
    public DateTime CreatedAt { get; set; }
}
