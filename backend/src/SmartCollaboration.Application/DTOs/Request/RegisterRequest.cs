namespace SmartCollaboration.Application.DTOs.Request;

public class RegisterRequest
{
    public string Username { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string Code { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string ConfirmPassword { get; set; } = null!;
    public long RoleId { get; set; } = 4;
}
