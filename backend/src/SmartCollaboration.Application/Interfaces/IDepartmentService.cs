using SmartCollaboration.Application.DTOs.Response;

namespace SmartCollaboration.Application.Interfaces;

public interface IDepartmentService
{
    Task<ApiResponse<List<DepartmentResponse>>> GetTreeAsync();
    Task<ApiResponse<DepartmentResponse>> GetByIdAsync(long id);
    Task<ApiResponse<DepartmentResponse>> CreateAsync(CreateDepartmentRequest request);
    Task<ApiResponse<DepartmentResponse>> UpdateAsync(long id, UpdateDepartmentRequest request);
    Task<ApiResponse> DeleteAsync(long id);
}

public class CreateDepartmentRequest
{
    public string Name { get; set; } = null!;
    public string? Code { get; set; }
    public long? ParentId { get; set; }
    public long CompanyId { get; set; }
    public long? ManagerId { get; set; }
    public int Sort { get; set; }
    public string? Description { get; set; }
}

public class UpdateDepartmentRequest
{
    public string Name { get; set; } = null!;
    public string? Code { get; set; }
    public long? ParentId { get; set; }
    public long? ManagerId { get; set; }
    public int Sort { get; set; }
    public string? Description { get; set; }
}

public class DepartmentResponse
{
    public long Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Code { get; set; }
    public long? ParentId { get; set; }
    public long CompanyId { get; set; }
    public long? ManagerId { get; set; }
    public string? ManagerName { get; set; }
    public int Sort { get; set; }
    public int Level { get; set; }
    public string? Path { get; set; }
    public string? Description { get; set; }
    public int EmployeeCount { get; set; }
    public List<DepartmentResponse> Children { get; set; } = [];
    public DateTime CreatedAt { get; set; }
}
