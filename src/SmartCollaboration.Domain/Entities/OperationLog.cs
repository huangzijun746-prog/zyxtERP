namespace SmartCollaboration.Domain.Entities;

public class OperationLog
{
    public long Id { get; set; }
    public long? UserId { get; set; }
    public string? Username { get; set; }
    public string Module { get; set; } = null!;
    public string Action { get; set; } = null!;
    public string? Description { get; set; }
    public string? TargetType { get; set; }
    public long? TargetId { get; set; }
    public string? RequestUrl { get; set; }
    public string? RequestMethod { get; set; }
    public string? RequestBody { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public int? ElapsedMs { get; set; }
    public bool IsSuccess { get; set; } = true;
    public string? ErrorMessage { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User? User { get; set; }
}
