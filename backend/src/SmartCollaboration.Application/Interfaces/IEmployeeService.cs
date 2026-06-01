using Microsoft.AspNetCore.Http;
using SmartCollaboration.Application.DTOs.Response;

namespace SmartCollaboration.Application.Interfaces;

public interface IEmployeeService
{
    Task<ApiResponse<PageResult<EmployeeResponse>>> GetListAsync(EmployeeQueryRequest request);
    Task<ApiResponse<EmployeeResponse>> GetByIdAsync(long id);
    Task<ApiResponse<EmployeeResponse>> CreateAsync(CreateEmployeeRequest request);
    Task<ApiResponse<EmployeeResponse>> UpdateAsync(long id, UpdateEmployeeRequest request);
    Task<ApiResponse> DeleteAsync(long id);
    Task<ApiResponse<List<RoleInfo>>> GetRolesAsync(long employeeId);
    Task<ApiResponse> AssignRolesAsync(long employeeId, List<long> roleIds);
    Task<ApiResponse<ImportResult>> ImportExcelAsync(IFormFile file);
    Task<byte[]> ExportExcelAsync(EmployeeQueryRequest request);
}

public class EmployeeQueryRequest
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 15;
    public string? Keyword { get; set; }
    public long? DepartmentId { get; set; }
    public int? Status { get; set; }
}

public class CreateEmployeeRequest
{
    public string Name { get; set; } = null!;
    public int Gender { get; set; }
    public long DepartmentId { get; set; }
    public string? Position { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? IdCard { get; set; }
    public DateOnly? Birthday { get; set; }
    public DateOnly EntryDate { get; set; }
    public string? Education { get; set; }
    public string? EmergencyContact { get; set; }
    public string? EmergencyPhone { get; set; }
}

public class UpdateEmployeeRequest
{
    public string Name { get; set; } = null!;
    public int Gender { get; set; }
    public long DepartmentId { get; set; }
    public string? Position { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? IdCard { get; set; }
    public DateOnly? Birthday { get; set; }
    public DateOnly EntryDate { get; set; }
    public int Status { get; set; }
    public string? Education { get; set; }
    public int? WorkYears { get; set; }
    public string? EmergencyContact { get; set; }
    public string? EmergencyPhone { get; set; }
}

public class EmployeeResponse
{
    public long Id { get; set; }
    public string EmployeeNo { get; set; } = null!;
    public string Name { get; set; } = null!;
    public int Gender { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Avatar { get; set; }
    public long DepartmentId { get; set; }
    public string? DepartmentName { get; set; }
    public string? Position { get; set; }
    public DateOnly? EntryDate { get; set; }
    public int Status { get; set; }
    public string? Education { get; set; }
    public int? WorkYears { get; set; }
    public List<RoleInfo> Roles { get; set; } = [];
    public long? UserId { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class RoleInfo
{
    public long Id { get; set; }
    public string Name { get; set; } = null!;
    public string Code { get; set; } = null!;
}

public class ImportResult
{
    public int SuccessCount { get; set; }
    public int FailCount { get; set; }
    public List<string> Errors { get; set; } = [];
}
