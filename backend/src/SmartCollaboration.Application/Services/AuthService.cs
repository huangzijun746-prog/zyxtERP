using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SmartCollaboration.Application.DTOs.Request;
using SmartCollaboration.Application.DTOs.Response;
using SmartCollaboration.Application.Interfaces;
using SmartCollaboration.Domain.Entities;
using SmartCollaboration.Infrastructure.Data;

namespace SmartCollaboration.Application.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;

    public AuthService(AppDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    public async Task<ApiResponse<LoginResponse>> LoginAsync(string username, string password, string ipAddress)
    {
        var user = await _db.Users
            .Include(u => u.Employee)
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role).ThenInclude(r => r.RolePermissions).ThenInclude(rp => rp.Permission)
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role).ThenInclude(r => r.RoleMenus).ThenInclude(rm => rm.Menu)
            .AsSplitQuery()
            .FirstOrDefaultAsync(u => u.Username == username || u.Phone == username);

        if (user == null)
            return ApiResponse<LoginResponse>.Fail(400, "用户名或密码错误");

        if (!user.IsActive)
            return ApiResponse<LoginResponse>.Fail(403, "账号已被禁用");

        if (user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTime.UtcNow)
            return ApiResponse<LoginResponse>.Fail(423, $"账号已被锁定，请于 {user.LockoutEnd.Value.ToLocalTime():yyyy-MM-dd HH:mm} 后重试");

        if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
        {
            user.LoginFailedCount++;
            if (user.LoginFailedCount >= 5)
                user.LockoutEnd = DateTime.UtcNow.AddMinutes(30);
            await _db.SaveChangesAsync();
            return ApiResponse<LoginResponse>.Fail(400, "用户名或密码错误");
        }

        user.LoginFailedCount = 0;
        user.LockoutEnd = null;
        user.LastLoginAt = DateTime.UtcNow;
        user.LastLoginIp = ipAddress;

        var (accessToken, expiresIn) = GenerateAccessToken(user);
        var refreshToken = GenerateRefreshToken();

        _db.UserTokens.Add(new UserToken
        {
            UserId = user.Id,
            RefreshToken = refreshToken,
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        });

        _db.LoginLogs.Add(new LoginLog
        {
            UserId = user.Id,
            Username = user.Username,
            IpAddress = ipAddress,
            LoginType = Domain.Enums.LoginType.Login,
            IsSuccess = true,
            CreatedAt = DateTime.UtcNow
        });

        await _db.SaveChangesAsync();

        var userInfo = BuildUserInfo(user);

        return ApiResponse<LoginResponse>.Ok(new LoginResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresIn = expiresIn,
            User = userInfo
        }, "登录成功");
    }

    public async Task<ApiResponse<LoginResponse>> RegisterAsync(string username, string phone, string password, long roleId = 4)
    {
        if (await _db.Users.AnyAsync(u => u.Username == username))
            return ApiResponse<LoginResponse>.Fail(400, "用户名已存在");

        // 获取总公司部门作为默认部门
        var defaultDept = await _db.Departments.FirstOrDefaultAsync(d => d.Code == "HQ") 
            ?? await _db.Departments.FirstOrDefaultAsync();
        
        // 创建员工记录
        var employee = new Employee
        {
            EmployeeNo = await GenerateEmployeeNo(),
            Name = username,
            Gender = Domain.Enums.Gender.Male,
            Phone = phone,
            Email = $"{username}@fashion.com",
            DepartmentId = defaultDept?.Id ?? 1,
            Position = "普通员工",
            EntryDate = DateOnly.FromDateTime(DateTime.UtcNow),
            Status = Domain.Enums.EmployeeStatus.Active,
            CreatedAt = DateTime.UtcNow
        };
        _db.Employees.Add(employee);
        await _db.SaveChangesAsync();

        var user = new User
        {
            Username = username,
            Phone = phone,
            Email = $"{username}@fashion.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
            IsActive = true,
            EmployeeId = employee.Id,
            CreatedAt = DateTime.UtcNow
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        // 根据选择的角色分配权限
        var role = await _db.Roles.FirstOrDefaultAsync(r => r.Id == roleId);
        if (role != null)
        {
            _db.UserRoles.Add(new UserRole
            {
                UserId = user.Id,
                RoleId = role.Id
            });
        }

        var (accessToken, expiresIn) = GenerateAccessToken(user);
        var refreshToken = GenerateRefreshToken();

        _db.UserTokens.Add(new UserToken
        {
            UserId = user.Id,
            RefreshToken = refreshToken,
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        });

        await _db.SaveChangesAsync();

        // 重新获取用户，包含角色和权限信息
        var savedUser = await _db.Users
            .Include(u => u.Employee)
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role).ThenInclude(r => r.RolePermissions).ThenInclude(rp => rp.Permission)
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role).ThenInclude(r => r.RoleMenus).ThenInclude(rm => rm.Menu)
            .AsSplitQuery()
            .FirstOrDefaultAsync(u => u.Id == user.Id);

        return ApiResponse<LoginResponse>.Ok(new LoginResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresIn = expiresIn,
            User = savedUser != null ? BuildUserInfo(savedUser) : new UserInfo { Id = user.Id, Username = user.Username, Phone = user.Phone }
        }, "注册成功");
    }

    private async Task<string> GenerateEmployeeNo()
    {
        var lastEmployee = await _db.Employees.OrderByDescending(e => e.EmployeeNo).FirstOrDefaultAsync();
        if (lastEmployee == null)
            return "E0001";
        
        var numStr = new string(lastEmployee.EmployeeNo.SkipWhile(c => c == 'E').ToArray());
        if (int.TryParse(numStr, out var num))
            return $"E{(num + 1):D4}";
        return "E0001";
    }

    public async Task<ApiResponse<LoginResponse>> RefreshTokenAsync(string refreshToken, string ipAddress)
    {
        var storedToken = await _db.UserTokens
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.RefreshToken == refreshToken);

        if (storedToken == null || storedToken.ExpiresAt < DateTime.UtcNow || storedToken.RevokedAt != null)
            return ApiResponse<LoginResponse>.Fail(401, "刷新令牌无效或已过期");

        var user = await _db.Users
            .Include(u => u.Employee)
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role).ThenInclude(r => r.RolePermissions).ThenInclude(rp => rp.Permission)
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role).ThenInclude(r => r.RoleMenus).ThenInclude(rm => rm.Menu)
            .AsSplitQuery()
            .FirstOrDefaultAsync(u => u.Id == storedToken.UserId);

        if (user == null || !user.IsActive)
            return ApiResponse<LoginResponse>.Fail(401, "用户无效或已禁用");

        storedToken.RevokedAt = DateTime.UtcNow;

        var (newAccessToken, expiresIn) = GenerateAccessToken(user);
        var newRefreshToken = GenerateRefreshToken();

        _db.UserTokens.Add(new UserToken
        {
            UserId = user.Id,
            RefreshToken = newRefreshToken,
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        });

        await _db.SaveChangesAsync();

        return ApiResponse<LoginResponse>.Ok(new LoginResponse
        {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshToken,
            ExpiresIn = expiresIn,
            User = BuildUserInfo(user)
        }, "令牌刷新成功");
    }

    public async Task<ApiResponse> LogoutAsync(long userId)
    {
        var tokens = await _db.UserTokens
            .Where(t => t.UserId == userId && t.RevokedAt == null)
            .ToListAsync();

        foreach (var t in tokens)
            t.RevokedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return ApiResponse.Ok("已退出");
    }

    public async Task<ApiResponse> DeactivateAccountAsync(long userId, string password)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId && !u.IsDeleted);
        if (user == null)
            return ApiResponse.Fail(404, "用户不存在");

        if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            return ApiResponse.Fail(400, "密码错误，无法注销");

        user.IsActive = false;
        user.IsDeleted = true;
        user.UpdatedAt = DateTime.UtcNow;

        var tokens = await _db.UserTokens
            .Where(t => t.UserId == userId && t.RevokedAt == null)
            .ToListAsync();
        foreach (var t in tokens)
            t.RevokedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return ApiResponse.Ok("账号已注销");
    }

    public async Task<ApiResponse<List<UserListResponse>>> GetUsersAsync()
    {
        var users = await _db.Users
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .OrderByDescending(u => u.CreatedAt)
            .Select(u => new UserListResponse
            {
                Id = u.Id,
                Username = u.Username,
                Email = u.Email,
                Phone = u.Phone,
                IsActive = u.IsActive,
                RoleName = u.UserRoles.FirstOrDefault()!.Role.Name,
                RoleId = u.UserRoles.FirstOrDefault()!.Role.Id,
                CreatedAt = u.CreatedAt
            })
            .ToListAsync();

        return ApiResponse<List<UserListResponse>>.Ok(users);
    }

    public async Task<ApiResponse> UpgradeUserRoleAsync(long userId, long roleId)
    {
        var user = await _db.Users
            .Include(u => u.UserRoles)
            .FirstOrDefaultAsync(u => u.Id == userId && !u.IsDeleted);

        if (user == null)
            return ApiResponse.Fail(404, "用户不存在");

        var role = await _db.Roles.FirstOrDefaultAsync(r => r.Id == roleId && !r.IsDeleted);
        if (role == null)
            return ApiResponse.Fail(404, "角色不存在");

        var existingUserRoles = user.UserRoles.ToList();
        _db.UserRoles.RemoveRange(existingUserRoles);

        _db.UserRoles.Add(new UserRole
        {
            UserId = userId,
            RoleId = roleId
        });

        await _db.SaveChangesAsync();
        return ApiResponse.Ok("角色升级成功");
    }

    public async Task<ApiResponse<UserInfo>> UpdateProfileAsync(long userId, UpdateProfileRequest request)
    {
        var user = await _db.Users
            .Include(u => u.Employee)
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role).ThenInclude(r => r.RolePermissions).ThenInclude(rp => rp.Permission)
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role).ThenInclude(r => r.RoleMenus).ThenInclude(rm => rm.Menu)
            .AsSplitQuery()
            .FirstOrDefaultAsync(u => u.Id == userId && !u.IsDeleted);

        if (user == null)
            return ApiResponse<UserInfo>.Fail(404, "用户不存在");

        if (request.Email != null)
            user.Email = request.Email;
        if (request.Phone != null)
            user.Phone = request.Phone;

        if (user.Employee != null)
        {
            if (request.Gender != null)
                user.Employee.Gender = request.Gender.ToLower() == "female"
                    ? Domain.Enums.Gender.Female
                    : Domain.Enums.Gender.Male;
            if (request.Birthday != null && DateOnly.TryParse(request.Birthday, out var birthday))
                user.Employee.Birthday = birthday;
        }

        user.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return ApiResponse<UserInfo>.Ok(BuildUserInfo(user), "个人信息已更新");
    }

    private (string token, int expiresIn) GenerateAccessToken(User user)
    {
        var jwtSection = _config.GetSection("Jwt");
        var secretKey = jwtSection["SecretKey"]!;
        var issuer = jwtSection["Issuer"]!;
        var audience = jwtSection["Audience"]!;
        var expiresIn = int.Parse(jwtSection["AccessTokenExpirationMinutes"] ?? "15");

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        
        // 获取用户权限
        var permissions = user.UserRoles
            .SelectMany(ur => ur.Role.RolePermissions)
            .Select(rp => rp.Permission.Code)
            .Distinct()
            .ToList();

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim("employeeId", user.EmployeeId?.ToString() ?? ""),
            new Claim("permissions", string.Join(",", permissions))
        };

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddMinutes(expiresIn),
            Issuer = issuer,
            Audience = audience,
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        };

        var handler = new JwtSecurityTokenHandler();
        return (handler.WriteToken(handler.CreateToken(tokenDescriptor)), expiresIn * 60);
    }

    private static string GenerateRefreshToken()
    {
        var bytes = RandomNumberGenerator.GetBytes(64);
        return Convert.ToBase64String(bytes);
    }

    private static UserInfo BuildUserInfo(User user)
    {
        var permissions = user.UserRoles
            .SelectMany(ur => ur.Role.RolePermissions)
            .Select(rp => rp.Permission.Code)
            .Distinct()
            .ToList();

        var allMenus = user.UserRoles
            .SelectMany(ur => ur.Role.RoleMenus)
            .Select(rm => rm.Menu)
            .Where(m => !m.IsDeleted)
            .DistinctBy(m => m.Id)
            .OrderBy(m => m.Sort)
            .ToList();

        return new UserInfo
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            Phone = user.Phone,
            Avatar = user.Avatar,
            Gender = user.Employee?.Gender.ToString().ToLower(),
            Birthday = user.Employee?.Birthday?.ToString("yyyy-MM-dd"),
            JoinDate = user.Employee?.EntryDate.ToString("yyyy-MM-dd"),
            Position = user.Employee?.Position,
            EmployeeNo = user.Employee?.EmployeeNo,
            Permissions = permissions,
            Menus = BuildMenuTree(allMenus)
        };
    }

    private static List<MenuInfo> BuildMenuTree(List<Menu> menus)
    {
        var lookup = menus.ToDictionary(
            m => m.Id,
            m => new MenuInfo
            {
                Id = m.Id,
                ParentId = m.ParentId,
                Name = m.Name,
                Path = m.Path,
                Component = m.Component,
                Icon = m.Icon,
                Sort = m.Sort,
                Type = m.Type.ToString(),
                Children = []
            });

        var roots = new List<MenuInfo>();
        foreach (var menu in menus.OrderBy(m => m.ParentId.HasValue).ThenBy(m => m.Sort))
        {
            var node = lookup[menu.Id];
            if (menu.ParentId is null)
                roots.Add(node);
            else if (lookup.TryGetValue(menu.ParentId.Value, out var parent))
                parent.Children.Add(node);
        }

        return roots.OrderBy(m => m.Sort).ToList();
    }
}
