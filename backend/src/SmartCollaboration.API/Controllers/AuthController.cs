using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCollaboration.Application.DTOs.Request;
using SmartCollaboration.Application.DTOs.Response;
using SmartCollaboration.Application.Interfaces;

namespace SmartCollaboration.API.Controllers;

[ApiController]
[Route("api/v1/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public async Task<ApiResponse<LoginResponse>> Login([FromBody] LoginRequest request)
    {
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        return await _authService.LoginAsync(request.Username, request.Password, ip);
    }

    [HttpPost("register")]
    public async Task<ApiResponse<LoginResponse>> Register([FromBody] RegisterRequest request)
    {
        return await _authService.RegisterAsync(request.Username, request.Phone, request.Password, request.RoleId);
    }

    [HttpPost("refresh-token")]
    public async Task<ApiResponse<LoginResponse>> RefreshToken([FromBody] RefreshTokenRequest request)
    {
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        return await _authService.RefreshTokenAsync(request.RefreshToken, ip);
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<ActionResult<ApiResponse>> Logout()
    {
        var userIdStr = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdStr) || !long.TryParse(userIdStr, out var userId))
        {
            return BadRequest(ApiResponse.Fail(400, "用户身份验证失败"));
        }
        return Ok(await _authService.LogoutAsync(userId));
    }

    [HttpPost("deactivate")]
    [Authorize]
    public async Task<ActionResult<ApiResponse>> Deactivate([FromBody] DeactivateRequest request)
    {
        var userIdStr = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdStr) || !long.TryParse(userIdStr, out var userId))
            return BadRequest(ApiResponse.Fail(400, "用户身份验证失败"));
        return Ok(await _authService.DeactivateAccountAsync(userId, request.Password));
    }

    [HttpGet("current-user")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<object>>> GetCurrentUser()
    {
        var userIdStr = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdStr) || !long.TryParse(userIdStr, out var userId))
        {
            return BadRequest(ApiResponse<object>.Fail(400, "用户身份验证失败"));
        }
        return Ok(ApiResponse<object>.Ok(new { UserId = userId, Username = User.Identity?.Name }));
    }

    [HttpGet("users")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<List<UserListResponse>>>> GetUsers()
    {
        return Ok(await _authService.GetUsersAsync());
    }

    [HttpPut("users/{userId}/role")]
    [Authorize]
    public async Task<ActionResult<ApiResponse>> UpgradeUserRole(long userId, [FromBody] UpgradeUserRoleRequest request)
    {
        return Ok(await _authService.UpgradeUserRoleAsync(userId, request.RoleId));
    }

    [HttpPut("profile")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<UserInfo>>> UpdateProfile([FromBody] UpdateProfileRequest request)
    {
        var userIdStr = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdStr) || !long.TryParse(userIdStr, out var userId))
            return BadRequest(ApiResponse<UserInfo>.Fail(400, "用户身份验证失败"));
        return Ok(await _authService.UpdateProfileAsync(userId, request));
    }
}
