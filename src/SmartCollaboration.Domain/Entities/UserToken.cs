namespace SmartCollaboration.Domain.Entities;

public class UserToken
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public string RefreshToken { get; set; } = null!;
    public DateTime ExpiresAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? RevokedAt { get; set; }
    public string? ReplacedByToken { get; set; }
    public string? DeviceInfo { get; set; }

    public User User { get; set; } = null!;
}
