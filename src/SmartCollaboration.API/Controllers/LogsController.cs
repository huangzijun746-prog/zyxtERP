using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCollaboration.Application.DTOs.Response;
using SmartCollaboration.Application.Interfaces;

namespace SmartCollaboration.API.Controllers;

[ApiController]
[Route("api/v1/logs")]
[Authorize]
public class LogsController : ControllerBase
{
    private readonly ILogService _service;

    public LogsController(ILogService service)
    {
        _service = service;
    }

    [HttpGet("operation")]
    public async Task<ApiResponse<PageResult<OperationLogResponse>>> GetOperationLogs([FromQuery] LogQueryRequest request)
        => await _service.GetOperationLogsAsync(request);

    [HttpGet("operation/{id}")]
    public async Task<ApiResponse<OperationLogResponse>> GetOperationLog(long id)
        => await _service.GetOperationLogByIdAsync(id);

    [HttpGet("login")]
    public async Task<ApiResponse<PageResult<LoginLogResponse>>> GetLoginLogs([FromQuery] LogQueryRequest request)
        => await _service.GetLoginLogsAsync(request);
}
