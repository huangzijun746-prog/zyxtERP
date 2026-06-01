namespace SmartCollaboration.Application.DTOs.Response;

public class UserListResponse
{
    public long Id { get; set; }
    public string Username { get; set; } = null!;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public bool IsActive { get; set; }
    public string? RoleName { get; set; }
    public long? RoleId { get; set; }
    public DateTime CreatedAt { get; set; }
}
