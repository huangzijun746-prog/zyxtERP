namespace SmartCollaboration.Application.DTOs.Response;

public class LoginResponse
{
    public string AccessToken { get; set; } = null!;
    public string RefreshToken { get; set; } = null!;
    public int ExpiresIn { get; set; }
    public UserInfo User { get; set; } = null!;
}

public class UserInfo
{
    public long Id { get; set; }
    public string Username { get; set; } = null!;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Avatar { get; set; }
    public string? Gender { get; set; }
    public string? Birthday { get; set; }
    public string? JoinDate { get; set; }
    public string? Position { get; set; }
    public string? EmployeeNo { get; set; }
    public List<string> Permissions { get; set; } = [];
    public List<MenuInfo> Menus { get; set; } = [];
}

public class MenuInfo
{
    public long Id { get; set; }
    public long? ParentId { get; set; }
    public string Name { get; set; } = null!;
    public string? Path { get; set; }
    public string? Component { get; set; }
    public string? Icon { get; set; }
    public int Sort { get; set; }
    public string? Type { get; set; }
    public List<MenuInfo> Children { get; set; } = [];
}
