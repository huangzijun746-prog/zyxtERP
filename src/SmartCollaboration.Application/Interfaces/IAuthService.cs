using SmartCollaboration.Application.DTOs.Response;

namespace SmartCollaboration.Application.Interfaces;

public interface IAuthService
{
    Task<ApiResponse<LoginResponse>> LoginAsync(string username, string password, string ipAddress);
    Task<ApiResponse<LoginResponse>> RegisterAsync(string username, string phone, string password);
    Task<ApiResponse<LoginResponse>> RefreshTokenAsync(string refreshToken, string ipAddress);
    Task<ApiResponse> LogoutAsync(long userId);
}
