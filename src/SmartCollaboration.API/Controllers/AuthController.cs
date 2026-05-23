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
        return await _authService.RegisterAsync(request.Username, request.Phone, request.Password);
    }

    [HttpPost("refresh-token")]
    public async Task<ApiResponse<LoginResponse>> RefreshToken([FromBody] RefreshTokenRequest request)
    {
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        return await _authService.RefreshTokenAsync(request.RefreshToken, ip);
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<ApiResponse> Logout()
    {
        var userId = long.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        return await _authService.LogoutAsync(userId);
    }

    [HttpGet("current-user")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<object>>> GetCurrentUser()
    {
        var userId = long.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        // For simplicity, re-login logic — in production, cache user info
        return Ok(ApiResponse<object>.Ok(new { UserId = userId, Username = User.Identity?.Name }));
    }
}
