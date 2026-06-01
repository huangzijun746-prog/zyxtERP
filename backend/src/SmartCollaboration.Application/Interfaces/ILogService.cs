using SmartCollaboration.Application.DTOs.Response;

namespace SmartCollaboration.Application.Interfaces;

public interface ILogService
{
    Task<ApiResponse<PageResult<OperationLogResponse>>> GetOperationLogsAsync(LogQueryRequest request);
    Task<ApiResponse<PageResult<LoginLogResponse>>> GetLoginLogsAsync(LogQueryRequest request);
    Task<ApiResponse<OperationLogResponse>> GetOperationLogByIdAsync(long id);
}

public class LogQueryRequest
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string? Module { get; set; }
    public string? Action { get; set; }
    public string? Username { get; set; }
    public bool? IsSuccess { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public string? Keyword { get; set; }
}

public class OperationLogResponse
{
    public long Id { get; set; }
    public long? UserId { get; set; }
    public string? Username { get; set; }
    public string Module { get; set; } = null!;
    public string Action { get; set; } = null!;
    public string? Description { get; set; }
    public string? TargetType { get; set; }
    public long? TargetId { get; set; }
    public string? RequestUrl { get; set; }
    public string? RequestMethod { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public int? ElapsedMs { get; set; }
    public bool IsSuccess { get; set; }
    public string? ErrorMessage { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class LoginLogResponse
{
    public long Id { get; set; }
    public long? UserId { get; set; }
    public string? Username { get; set; }
    public string LoginType { get; set; } = null!;
    public bool IsSuccess { get; set; }
    public string? FailReason { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public string? Location { get; set; }
    public DateTime CreatedAt { get; set; }
}
