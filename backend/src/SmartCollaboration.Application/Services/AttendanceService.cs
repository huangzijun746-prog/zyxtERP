using Microsoft.EntityFrameworkCore;
using SmartCollaboration.Application.DTOs.Response;
using SmartCollaboration.Application.Interfaces;
using SmartCollaboration.Domain.Entities;
using SmartCollaboration.Infrastructure.Data;

namespace SmartCollaboration.Application.Services;

public class AttendanceService : IAttendanceService
{
    private readonly AppDbContext _db;

    public AttendanceService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ApiResponse<AttendanceResponse>> CheckInAsync(long employeeId, string? location, string? ip)
    {
        var employee = await _db.Employees.FindAsync(employeeId);
        if (employee == null)
            return ApiResponse<AttendanceResponse>.Fail(404, "员工不存在");

        var today = DateTime.UtcNow.Date;
        var existing = await _db.Attendances
            .FirstOrDefaultAsync(a => a.EmployeeId == employeeId && a.CheckInTime.Date == today);

        if (existing != null)
            return ApiResponse<AttendanceResponse>.Fail(400, "今日已打卡");

        var attendance = new Attendance
        {
            EmployeeId = employeeId,
            CheckInTime = DateTime.UtcNow,
            CheckInLocation = location,
            CheckInIp = ip,
            CreatedAt = DateTime.UtcNow
        };

        _db.Attendances.Add(attendance);
        await _db.SaveChangesAsync();

        return ApiResponse<AttendanceResponse>.Ok(MapToResponse(attendance, employee), "打卡成功");
    }

    public async Task<ApiResponse<AttendanceResponse>> CheckOutAsync(long attendanceId)
    {
        var attendance = await _db.Attendances
            .Include(a => a.Employee)
            .FirstOrDefaultAsync(a => a.Id == attendanceId);

        if (attendance == null)
            return ApiResponse<AttendanceResponse>.Fail(404, "打卡记录不存在");

        if (attendance.CheckOutTime.HasValue)
            return ApiResponse<AttendanceResponse>.Fail(400, "已签退，不可重复操作");

        attendance.CheckOutTime = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return ApiResponse<AttendanceResponse>.Ok(MapToResponse(attendance, attendance.Employee), "签退成功");
    }

    public async Task<ApiResponse<PageResult<AttendanceResponse>>> GetRecordsAsync(AttendanceQueryRequest request)
    {
        var query = _db.Attendances
            .Include(a => a.Employee).ThenInclude(e => e.Department)
            .AsQueryable();

        if (request.EmployeeId.HasValue)
            query = query.Where(a => a.EmployeeId == request.EmployeeId.Value);
        if (request.DepartmentId.HasValue)
            query = query.Where(a => a.Employee.DepartmentId == request.DepartmentId.Value);
        if (request.StartDate.HasValue)
            query = query.Where(a => a.CheckInTime >= request.StartDate.Value);
        if (request.EndDate.HasValue)
            query = query.Where(a => a.CheckInTime <= request.EndDate.Value.AddDays(1));

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(a => a.CheckInTime)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(a => new AttendanceResponse
            {
                Id = a.Id,
                EmployeeId = a.EmployeeId,
                EmployeeName = a.Employee.Name,
                DepartmentName = a.Employee.Department != null ? a.Employee.Department.Name : null,
                CheckInTime = a.CheckInTime,
                CheckOutTime = a.CheckOutTime,
                CheckInLocation = a.CheckInLocation,
                CheckOutLocation = a.CheckOutLocation,
                Remark = a.Remark,
                Status = a.CheckInTime.Hour >= 9 ? "late" : "normal",
                CreatedAt = a.CreatedAt
            })
            .ToListAsync();

        return ApiResponse<PageResult<AttendanceResponse>>.Ok(new PageResult<AttendanceResponse>
        {
            Items = items,
            Total = total,
            Page = request.Page,
            PageSize = request.PageSize
        });
    }

    public async Task<ApiResponse<AttendanceResponse>> GetTodayStatusAsync(long employeeId)
    {
        var today = DateTime.UtcNow.Date;
        var attendance = await _db.Attendances
            .Include(a => a.Employee)
            .FirstOrDefaultAsync(a => a.EmployeeId == employeeId && a.CheckInTime.Date == today);

        if (attendance == null)
        {
            var employee = await _db.Employees.FindAsync(employeeId);
            return ApiResponse<AttendanceResponse>.Ok(new AttendanceResponse
            {
                EmployeeId = employeeId,
                EmployeeName = employee?.Name ?? "",
                Status = "not_checked"
            }, "今日未打卡");
        }

        return ApiResponse<AttendanceResponse>.Ok(MapToResponse(attendance, attendance.Employee));
    }

    public async Task<ApiResponse<AttendanceStatsResponse>> GetStatsAsync(long employeeId, string? period)
    {
        var now = DateTime.UtcNow;
        var days = period switch { "7d" => 7, "30d" => 30, "90d" => 90, _ => 30 };
        var startDate = now.AddDays(-days);

        var records = await _db.Attendances
            .Include(a => a.Employee)
            .Where(a => a.EmployeeId == employeeId && a.CheckInTime >= startDate)
            .OrderByDescending(a => a.CheckInTime)
            .ToListAsync();

        var workDays = records.Count;
        var lateDays = records.Count(a => a.CheckInTime.Hour >= 9);
        var onTimeDays = workDays - lateDays;

        return ApiResponse<AttendanceStatsResponse>.Ok(new AttendanceStatsResponse
        {
            WorkDays = workDays,
            OnTimeDays = onTimeDays,
            LateDays = lateDays,
            AbsentDays = 0,
            OnTimeRate = workDays > 0 ? Math.Round((double)onTimeDays / workDays * 100, 1) : 0,
            RecentRecords = records.Take(10).Select(a => MapToResponse(a, a.Employee)).ToList()
        });
    }

    private static AttendanceResponse MapToResponse(Attendance a, Employee e) => new()
    {
        Id = a.Id,
        EmployeeId = a.EmployeeId,
        EmployeeName = e.Name,
        CheckInTime = a.CheckInTime,
        CheckOutTime = a.CheckOutTime,
        CheckInLocation = a.CheckInLocation,
        CheckOutLocation = a.CheckOutLocation,
        Remark = a.Remark,
        Status = a.CheckInTime.Hour >= 9 ? "late" : "normal",
        CreatedAt = a.CreatedAt
    };
}
