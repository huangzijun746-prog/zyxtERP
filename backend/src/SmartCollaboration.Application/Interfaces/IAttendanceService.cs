using SmartCollaboration.Application.DTOs.Response;

namespace SmartCollaboration.Application.Interfaces;

public interface IAttendanceService
{
    Task<ApiResponse<AttendanceResponse>> CheckInAsync(long employeeId, string? location, string? ip);
    Task<ApiResponse<AttendanceResponse>> CheckOutAsync(long attendanceId);
    Task<ApiResponse<PageResult<AttendanceResponse>>> GetRecordsAsync(AttendanceQueryRequest request);
    Task<ApiResponse<AttendanceResponse>> GetTodayStatusAsync(long employeeId);
    Task<ApiResponse<AttendanceStatsResponse>> GetStatsAsync(long employeeId, string? period);
}

public class AttendanceQueryRequest
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public long? EmployeeId { get; set; }
    public long? DepartmentId { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}

public class AttendanceResponse
{
    public long Id { get; set; }
    public long EmployeeId { get; set; }
    public string EmployeeName { get; set; } = "";
    public string? DepartmentName { get; set; }
    public DateTime CheckInTime { get; set; }
    public DateTime? CheckOutTime { get; set; }
    public string? CheckInLocation { get; set; }
    public string? CheckOutLocation { get; set; }
    public string? Remark { get; set; }
    public string Status { get; set; } = "normal";
    public DateTime CreatedAt { get; set; }
}

public class AttendanceStatsResponse
{
    public int WorkDays { get; set; }
    public int OnTimeDays { get; set; }
    public int LateDays { get; set; }
    public int AbsentDays { get; set; }
    public double OnTimeRate { get; set; }
    public List<AttendanceResponse> RecentRecords { get; set; } = [];
}
