using AutoMapper;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using SmartCollaboration.Application.DTOs.Response;
using SmartCollaboration.Application.Interfaces;
using SmartCollaboration.Domain.Entities;
using SmartCollaboration.Infrastructure.Data;

namespace SmartCollaboration.Application.Services;

public class EmployeeService : IEmployeeService
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;

    public EmployeeService(AppDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<ApiResponse<PageResult<EmployeeResponse>>> GetListAsync(EmployeeQueryRequest request)
    {
        if (request.Page < 1) request.Page = 1;
        if (request.PageSize < 1 || request.PageSize > 100) request.PageSize = 20;

        var query = _db.Employees
            .Include(e => e.Department)
            .Include(e => e.User).ThenInclude(u => u!.UserRoles).ThenInclude(ur => ur.Role)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Keyword))
        {
            var kw = request.Keyword.Trim();
            query = query.Where(e => e.Name.Contains(kw) || e.EmployeeNo.Contains(kw) || (e.Phone != null && e.Phone.Contains(kw)));
        }

        if (request.DepartmentId.HasValue)
        {
            var deptIds = await GetDepartmentAndChildrenIds(request.DepartmentId.Value);
            query = query.Where(e => deptIds.Contains(e.DepartmentId));
        }

        if (request.Status.HasValue)
            query = query.Where(e => (int)e.Status == request.Status.Value);

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(e => e.CreatedAt)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync();

        var dtos = items.Select(MapToResponse).ToList();

        var result = new PageResult<EmployeeResponse>
        {
            Items = dtos,
            Total = total,
            Page = request.Page,
            PageSize = request.PageSize
        };

        return ApiResponse<PageResult<EmployeeResponse>>.Ok(result);
    }

    public async Task<ApiResponse<EmployeeResponse>> GetByIdAsync(long id)
    {
        var emp = await _db.Employees
            .Include(e => e.Department)
            .Include(e => e.User).ThenInclude(u => u!.UserRoles).ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (emp == null)
            return ApiResponse<EmployeeResponse>.Fail(404, "员工不存在");

        return ApiResponse<EmployeeResponse>.Ok(MapToResponse(emp));
    }

    public async Task<ApiResponse<EmployeeResponse>> CreateAsync(CreateEmployeeRequest request)
    {
        if (!await _db.Departments.AnyAsync(d => d.Id == request.DepartmentId))
            return ApiResponse<EmployeeResponse>.Fail(400, "所属部门不存在");

        var emp = _mapper.Map<Employee>(request);
        emp.EmployeeNo = await GenerateEmployeeNo();
        emp.Status = Domain.Enums.EmployeeStatus.Active;
        emp.CreatedAt = DateTime.UtcNow;

        _db.Employees.Add(emp);
        await _db.SaveChangesAsync();

        emp = await _db.Employees.Include(e => e.Department).FirstAsync(e => e.Id == emp.Id);
        return ApiResponse<EmployeeResponse>.Ok(MapToResponse(emp), "员工添加成功");
    }

    public async Task<ApiResponse<EmployeeResponse>> UpdateAsync(long id, UpdateEmployeeRequest request)
    {
        var emp = await _db.Employees.FindAsync(id);
        if (emp == null)
            return ApiResponse<EmployeeResponse>.Fail(404, "员工不存在");

        if (!await _db.Departments.AnyAsync(d => d.Id == request.DepartmentId))
            return ApiResponse<EmployeeResponse>.Fail(400, "所属部门不存在");

        _mapper.Map(request, emp);
        emp.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        emp = await _db.Employees
            .Include(e => e.Department)
            .Include(e => e.User).ThenInclude(u => u!.UserRoles).ThenInclude(ur => ur.Role)
            .FirstAsync(e => e.Id == emp.Id);
        return ApiResponse<EmployeeResponse>.Ok(MapToResponse(emp), "员工更新成功");
    }

    public async Task<ApiResponse> DeleteAsync(long id)
    {
        var emp = await _db.Employees.FindAsync(id);
        if (emp == null)
            return ApiResponse.Fail(404, "员工不存在");

        emp.IsDeleted = true;
        emp.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return ApiResponse.Ok("员工已删除");
    }

    // === Role Assignment ===

    public async Task<ApiResponse<List<RoleInfo>>> GetRolesAsync(long employeeId)
    {
        var emp = await _db.Employees
            .Include(e => e.User).ThenInclude(u => u!.UserRoles).ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(e => e.Id == employeeId);

        if (emp == null)
            return ApiResponse<List<RoleInfo>>.Fail(404, "员工不存在");

        var roles = emp.User?.UserRoles
            .Select(ur => new RoleInfo { Id = ur.Role.Id, Name = ur.Role.Name, Code = ur.Role.Code })
            .ToList() ?? [];

        return ApiResponse<List<RoleInfo>>.Ok(roles);
    }

    public async Task<ApiResponse> AssignRolesAsync(long employeeId, List<long> roleIds)
    {
        var emp = await _db.Employees
            .Include(e => e.User)
            .FirstOrDefaultAsync(e => e.Id == employeeId);

        if (emp == null)
            return ApiResponse.Fail(404, "员工不存在");

        // Find or create User account
        var user = emp.User;
        if (user == null)
        {
            var randomPassword = GenerateRandomPassword();
            user = new User
            {
                Username = emp.EmployeeNo,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(randomPassword),
                EmployeeId = emp.Id,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
        }

        // Remove existing roles
        var existingRoles = await _db.UserRoles.Where(ur => ur.UserId == user.Id).ToListAsync();
        _db.UserRoles.RemoveRange(existingRoles);

        // Add new roles
        foreach (var roleId in roleIds)
        {
            if (await _db.Roles.AnyAsync(r => r.Id == roleId))
            {
                _db.UserRoles.Add(new UserRole { UserId = user.Id, RoleId = roleId });
            }
        }

        await _db.SaveChangesAsync();
        return ApiResponse.Ok("角色分配成功");
    }

    // === Excel Import/Export ===

    public async Task<ApiResponse<ImportResult>> ImportExcelAsync(IFormFile file)
    {
        var result = new ImportResult();

        if (file == null || file.Length == 0)
            return ApiResponse<ImportResult>.Fail(400, "请选择文件");

        try
        {
            using var stream = file.OpenReadStream();
            using var workbook = new XLWorkbook(stream);
            var worksheet = workbook.Worksheet(1);
            var rows = worksheet.RowsUsed().Skip(1); // skip header

            foreach (var row in rows)
            {
                try
                {
                    var name = row.Cell(1).GetString().Trim();
                    if (string.IsNullOrEmpty(name)) continue;

                    var emp = new Employee
                    {
                        Name = name,
                        Gender = ParseGender(row.Cell(2).GetString()),
                        Phone = row.Cell(3).GetString()?.Trim(),
                        Email = row.Cell(4).GetString()?.Trim(),
                        Position = row.Cell(5).GetString()?.Trim(),
                        DepartmentId = 1, // default department
                        EntryDate = DateOnly.FromDateTime(DateTime.UtcNow),
                        Status = Domain.Enums.EmployeeStatus.Active,
                        EmployeeNo = await GenerateEmployeeNo(),
                        CreatedAt = DateTime.UtcNow
                    };

                    _db.Employees.Add(emp);
                    await _db.SaveChangesAsync();
                    result.SuccessCount++;
                }
                catch (Exception ex)
                {
                    result.FailCount++;
                    result.Errors.Add($"第{row.RowNumber()}行: {ex.Message}");
                }
            }
        }
        catch (Exception ex)
        {
            return ApiResponse<ImportResult>.Fail(500, $"文件解析失败: {ex.Message}");
        }

        return ApiResponse<ImportResult>.Ok(result, $"导入完成：成功 {result.SuccessCount} 条，失败 {result.FailCount} 条");
    }

    public async Task<byte[]> ExportExcelAsync(EmployeeQueryRequest request)
    {
        var query = _db.Employees
            .Include(e => e.Department)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Keyword))
        {
            var kw = request.Keyword.Trim();
            query = query.Where(e => e.Name.Contains(kw) || e.EmployeeNo.Contains(kw) || (e.Phone != null && e.Phone.Contains(kw)));
        }
        if (request.DepartmentId.HasValue)
        {
            var deptIds = await GetDepartmentAndChildrenIds(request.DepartmentId.Value);
            query = query.Where(e => deptIds.Contains(e.DepartmentId));
        }
        if (request.Status.HasValue)
            query = query.Where(e => (int)e.Status == request.Status.Value);

        var items = await query.OrderBy(e => e.EmployeeNo).ToListAsync();

        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("员工列表");

        // Header
        var headers = new[] { "工号", "姓名", "性别", "手机号", "邮箱", "岗位", "所属部门", "入职日期", "状态" };
        for (int i = 0; i < headers.Length; i++)
            worksheet.Cell(1, i + 1).Value = headers[i];

        // Style header
        var headerRow = worksheet.Row(1);
        headerRow.Style.Font.Bold = true;
        headerRow.Style.Fill.BackgroundColor = XLColor.LightGray;

        // Data
        for (int i = 0; i < items.Count; i++)
        {
            var emp = items[i];
            var row = i + 2;
            worksheet.Cell(row, 1).Value = emp.EmployeeNo;
            worksheet.Cell(row, 2).Value = emp.Name;
            worksheet.Cell(row, 3).Value = emp.Gender == Domain.Enums.Gender.Male ? "男" : "女";
            worksheet.Cell(row, 4).Value = emp.Phone ?? "";
            worksheet.Cell(row, 5).Value = emp.Email ?? "";
            worksheet.Cell(row, 6).Value = emp.Position ?? "";
            worksheet.Cell(row, 7).Value = emp.Department?.Name ?? "";
            worksheet.Cell(row, 8).Value = emp.EntryDate.ToString("yyyy-MM-dd");
            worksheet.Cell(row, 9).Value = emp.Status == Domain.Enums.EmployeeStatus.Active ? "在职" : "离职";
        }

        worksheet.Columns().AdjustToContents();

        using var ms = new MemoryStream();
        workbook.SaveAs(ms);
        return ms.ToArray();
    }

    // === Private Helpers ===

    private static EmployeeResponse MapToResponse(Employee emp)
    {
        var roles = emp.User?.UserRoles
            .Select(ur => new RoleInfo { Id = ur.Role.Id, Name = ur.Role.Name, Code = ur.Role.Code })
            .ToList() ?? [];

        return new EmployeeResponse
        {
            Id = emp.Id,
            EmployeeNo = emp.EmployeeNo,
            Name = emp.Name,
            Gender = (int)emp.Gender,
            Phone = emp.Phone,
            Email = emp.Email,
            Avatar = emp.Avatar,
            DepartmentId = emp.DepartmentId,
            DepartmentName = emp.Department?.Name,
            Position = emp.Position,
            EntryDate = emp.EntryDate,
            Status = (int)emp.Status,
            Education = emp.Education,
            WorkYears = emp.WorkYears,
            Roles = roles,
            UserId = emp.User?.Id,
            CreatedAt = emp.CreatedAt
        };
    }

    private static Domain.Enums.Gender ParseGender(string? val)
    {
        if (string.IsNullOrWhiteSpace(val)) return Domain.Enums.Gender.Male;
        var v = val.Trim();
        if (v == "女" || v.Equals("female", StringComparison.OrdinalIgnoreCase)) return Domain.Enums.Gender.Female;
        return Domain.Enums.Gender.Male;
    }

    private async Task<string> GenerateEmployeeNo()
    {
        var count = await _db.Employees.CountAsync(e => e.CreatedAt.Date == DateTime.UtcNow.Date);
        return $"E{DateTime.UtcNow:yyyyMMdd}{(count + 1):D4}";
    }

    private async Task<List<long>> GetDepartmentAndChildrenIds(long departmentId)
    {
        var ids = new List<long> { departmentId };
        var children = await _db.Departments
            .Where(d => d.ParentId == departmentId)
            .Select(d => d.Id)
            .ToListAsync();

        foreach (var childId in children)
            ids.AddRange(await GetDepartmentAndChildrenIds(childId));

        return ids;
    }

    private string GenerateRandomPassword()
    {
        var chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%^&*";
        var random = new Random();
        return new string(Enumerable.Repeat(chars, 12)
            .Select(s => s[random.Next(s.Length)]).ToArray());
    }
}
