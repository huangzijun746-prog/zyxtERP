using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCollaboration.Application.DTOs.Response;
using SmartCollaboration.Application.Interfaces;

namespace SmartCollaboration.API.Controllers;

[ApiController]
[Route("api/v1/attendance")]
[Authorize]
public class AttendanceController : ControllerBase
{
    private readonly IAttendanceService _service;

    public AttendanceController(IAttendanceService service)
    {
        _service = service;
    }

    [HttpPost("check-in")]
    public async Task<ApiResponse<AttendanceResponse>> CheckIn([FromBody] CheckInRequest request)
    {
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        return await _service.CheckInAsync(request.EmployeeId, request.Location, ip);
    }

    [HttpPost("check-out/{attendanceId}")]
    public async Task<ApiResponse<AttendanceResponse>> CheckOut(long attendanceId)
        => await _service.CheckOutAsync(attendanceId);

    [HttpGet("records")]
    public async Task<ApiResponse<PageResult<AttendanceResponse>>> GetRecords([FromQuery] AttendanceQueryRequest request)
        => await _service.GetRecordsAsync(request);

    [HttpGet("today")]
    public async Task<ApiResponse<AttendanceResponse>> GetTodayStatus([FromQuery] long employeeId)
        => await _service.GetTodayStatusAsync(employeeId);

    [HttpGet("stats")]
    public async Task<ApiResponse<AttendanceStatsResponse>> GetStats([FromQuery] long employeeId, [FromQuery] string? period)
        => await _service.GetStatsAsync(employeeId, period);
}

public class CheckInRequest
{
    public long EmployeeId { get; set; }
    public string? Location { get; set; }
}
