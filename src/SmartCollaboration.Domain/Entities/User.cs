using SmartCollaboration.Domain.Common;

namespace SmartCollaboration.Domain.Entities;

public class User : BaseEntity
{
    public string Username { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Avatar { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime? LockoutEnd { get; set; }
    public int LoginFailedCount { get; set; } = 0;
    public DateTime? LastLoginAt { get; set; }
    public string? LastLoginIp { get; set; }
    public long? EmployeeId { get; set; }

    // Navigation properties
    public Employee? Employee { get; set; }
    public ICollection<UserToken> Tokens { get; set; } = new List<UserToken>();
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    public ICollection<NoticeReader> NoticeReaders { get; set; } = new List<NoticeReader>();
}
