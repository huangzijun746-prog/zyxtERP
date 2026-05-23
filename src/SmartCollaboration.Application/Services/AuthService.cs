using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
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
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role).ThenInclude(r => r.RolePermissions).ThenInclude(rp => rp.Permission)
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role).ThenInclude(r => r.RoleMenus).ThenInclude(rm => rm.Menu)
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

    public async Task<ApiResponse<LoginResponse>> RegisterAsync(string username, string phone, string password)
    {
        if (await _db.Users.AnyAsync(u => u.Username == username))
            return ApiResponse<LoginResponse>.Fail(400, "用户名已存在");

        var user = new User
        {
            Username = username,
            Phone = phone,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        var (accessToken, expiresIn) = GenerateAccessToken(user);
        var refreshToken = GenerateRefreshToken();

        _db.UserTokens.Add(new UserToken
        {
            UserId = user.Id,
            RefreshToken = refreshToken,
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        });

        await _db.SaveChangesAsync();

        return ApiResponse<LoginResponse>.Ok(new LoginResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresIn = expiresIn,
            User = new UserInfo { Id = user.Id, Username = user.Username, Phone = user.Phone }
        }, "注册成功");
    }

    public async Task<ApiResponse<LoginResponse>> RefreshTokenAsync(string refreshToken, string ipAddress)
    {
        var storedToken = await _db.UserTokens
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.RefreshToken == refreshToken);

        if (storedToken == null || storedToken.ExpiresAt < DateTime.UtcNow || storedToken.RevokedAt != null)
            return ApiResponse<LoginResponse>.Fail(401, "刷新令牌无效或已过期");

        var user = await _db.Users
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role).ThenInclude(r => r.RolePermissions).ThenInclude(rp => rp.Permission)
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role).ThenInclude(r => r.RoleMenus).ThenInclude(rm => rm.Menu)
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

    private (string token, int expiresIn) GenerateAccessToken(User user)
    {
        var jwtSection = _config.GetSection("Jwt");
        var secretKey = jwtSection["SecretKey"]!;
        var issuer = jwtSection["Issuer"]!;
        var audience = jwtSection["Audience"]!;
        var expiresIn = int.Parse(jwtSection["AccessTokenExpirationMinutes"] ?? "15");

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim("employeeId", user.EmployeeId?.ToString() ?? ""),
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
            Permissions = permissions,
            Menus = BuildMenuTree(allMenus)
        };
    }

    private static List<MenuInfo> BuildMenuTree(List<Menu> menus)
    {
        var roots = menus.Where(m => m.ParentId == null).Select(MapMenu).ToList();
        var lookup = menus.ToDictionary(m => m.Id, m => MapMenu(m));
        foreach (var menu in menus.Where(m => m.ParentId != null))
        {
            if (lookup.TryGetValue(menu.ParentId!.Value, out var parent))
                parent.Children.Add(lookup[menu.Id]);
        }
        return roots;

        static MenuInfo MapMenu(Menu m) => new()
        {
            Id = m.Id,
            ParentId = m.ParentId,
            Name = m.Name,
            Path = m.Path,
            Component = m.Component,
            Icon = m.Icon,
            Sort = m.Sort,
            Type = m.Type.ToString()
        };
    }
}
