using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCollaboration.Application.DTOs.Response;
using SmartCollaboration.Application.Interfaces;

namespace SmartCollaboration.API.Controllers;

[ApiController]
[Route("api/v1/statistics")]
[Authorize]
public class StatisticsController : ControllerBase
{
    private readonly IStatisticsService _service;

    public StatisticsController(IStatisticsService service)
    {
        _service = service;
    }

    [HttpGet("dashboard")]
    public async Task<ApiResponse<DashboardResponse>> GetDashboard()
        => await _service.GetDashboardAsync();

    [HttpGet("tasks")]
    public async Task<ApiResponse<TaskStatisticsResponse>> GetTaskStatistics([FromQuery] string? period)
        => await _service.GetTaskStatisticsAsync(period);

    [HttpGet("approvals")]
    public async Task<ApiResponse<ApprovalStatisticsResponse>> GetApprovalStatistics([FromQuery] string? period)
        => await _service.GetApprovalStatisticsAsync(period);

    [HttpGet("org")]
    public async Task<ApiResponse<OrgOverviewResponse>> GetOrgOverview()
        => await _service.GetOrgOverviewAsync();
}
