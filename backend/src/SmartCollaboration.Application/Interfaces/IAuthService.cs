using SmartCollaboration.Application.DTOs.Request;
using SmartCollaboration.Application.DTOs.Response;

namespace SmartCollaboration.Application.Interfaces;

public interface IAuthService
{
    Task<ApiResponse<LoginResponse>> LoginAsync(string username, string password, string ipAddress);
    Task<ApiResponse<LoginResponse>> RegisterAsync(string username, string phone, string password, long roleId = 4);
    Task<ApiResponse<LoginResponse>> RefreshTokenAsync(string refreshToken, string ipAddress);
    Task<ApiResponse> LogoutAsync(long userId);
    Task<ApiResponse> DeactivateAccountAsync(long userId, string password);
    Task<ApiResponse<List<UserListResponse>>> GetUsersAsync();
    Task<ApiResponse> UpgradeUserRoleAsync(long userId, long roleId);
    Task<ApiResponse<UserInfo>> UpdateProfileAsync(long userId, UpdateProfileRequest request);
}
