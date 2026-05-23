using SmartCollaboration.Domain.Enums;

namespace SmartCollaboration.Domain.Entities;

public class LoginLog
{
    public long Id { get; set; }
    public long? UserId { get; set; }
    public string? Username { get; set; }
    public LoginType LoginType { get; set; }
    public bool IsSuccess { get; set; }
    public string? FailReason { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public string? Location { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User? User { get; set; }
}
