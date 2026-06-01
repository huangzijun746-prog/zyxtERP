using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SmartCollaboration.Application.DTOs.Response;
using SmartCollaboration.Application.Interfaces;
using SmartCollaboration.Domain.Entities;
using SmartCollaboration.Infrastructure.Data;

namespace SmartCollaboration.Application.Services;

public class DepartmentService : IDepartmentService
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;

    public DepartmentService(AppDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<ApiResponse<List<DepartmentResponse>>> GetTreeAsync()
    {
        var departments = await _db.Departments
            .OrderBy(d => d.Sort)
            .ToListAsync();

        var lookup = departments.ToDictionary(d => d.Id, d => _mapper.Map<DepartmentResponse>(d));
        var tree = new List<DepartmentResponse>();

        foreach (var dept in departments)
        {
            var dto = lookup[dept.Id];
            if (dept.ParentId.HasValue && lookup.ContainsKey(dept.ParentId.Value))
                lookup[dept.ParentId.Value].Children.Add(dto);
            else
                tree.Add(dto);
        }

        return ApiResponse<List<DepartmentResponse>>.Ok(tree);
    }

    public async Task<ApiResponse<DepartmentResponse>> GetByIdAsync(long id)
    {
        var dept = await _db.Departments
            .Include(d => d.Manager)
            .Include(d => d.Employees)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (dept == null)
            return ApiResponse<DepartmentResponse>.Fail(404, "部门不存在");

        return ApiResponse<DepartmentResponse>.Ok(_mapper.Map<DepartmentResponse>(dept));
    }

    public async Task<ApiResponse<DepartmentResponse>> CreateAsync(CreateDepartmentRequest request)
    {
        if (await _db.Departments.AnyAsync(d => d.Name == request.Name && d.CompanyId == request.CompanyId))
            return ApiResponse<DepartmentResponse>.Fail(400, "部门名称已存在");

        var dept = _mapper.Map<Department>(request);
        dept.Level = 0;
        dept.Path = "";

        if (request.ParentId.HasValue)
        {
            var parent = await _db.Departments.FindAsync(request.ParentId.Value);
            if (parent == null)
                return ApiResponse<DepartmentResponse>.Fail(400, "父级部门不存在");
            dept.Level = parent.Level + 1;
        }

        _db.Departments.Add(dept);
        await _db.SaveChangesAsync();

        if (request.ParentId.HasValue)
        {
            var parent = await _db.Departments.FindAsync(request.ParentId.Value);
            dept.Path = parent!.Path + "/" + dept.Id;
        }
        else
        {
            dept.Path = "/" + dept.Id;
        }
        await _db.SaveChangesAsync();

        return ApiResponse<DepartmentResponse>.Ok(_mapper.Map<DepartmentResponse>(dept), "部门创建成功");
    }

    public async Task<ApiResponse<DepartmentResponse>> UpdateAsync(long id, UpdateDepartmentRequest request)
    {
        var dept = await _db.Departments.FindAsync(id);
        if (dept == null)
            return ApiResponse<DepartmentResponse>.Fail(404, "部门不存在");

        if (await _db.Departments.AnyAsync(d => d.Name == request.Name && d.CompanyId == dept.CompanyId && d.Id != id))
            return ApiResponse<DepartmentResponse>.Fail(400, "部门名称已存在");

        _mapper.Map(request, dept);
        dept.UpdatedAt = DateTime.UtcNow;

        if (request.ParentId != dept.ParentId)
        {
            dept.Level = 0;
            if (request.ParentId.HasValue)
            {
                var parent = await _db.Departments.FindAsync(request.ParentId.Value);
                if (parent != null)
                    dept.Level = parent.Level + 1;
            }
            dept.Path = request.ParentId.HasValue
                ? ((await _db.Departments.FindAsync(request.ParentId.Value))!.Path + "/" + dept.Id)
                : "/" + dept.Id;
        }

        await _db.SaveChangesAsync();
        return ApiResponse<DepartmentResponse>.Ok(_mapper.Map<DepartmentResponse>(dept), "部门更新成功");
    }

    public async Task<ApiResponse> DeleteAsync(long id)
    {
        var dept = await _db.Departments
            .Include(d => d.Children)
            .Include(d => d.Employees)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (dept == null)
            return ApiResponse.Fail(404, "部门不存在");

        if (dept.Children.Any(c => !c.IsDeleted))
            return ApiResponse.Fail(400, "该部门下存在子部门，无法删除");

        if (dept.Employees.Any(e => !e.IsDeleted))
            return ApiResponse.Fail(400, "该部门下存在员工，无法删除");

        dept.IsDeleted = true;
        dept.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return ApiResponse.Ok("部门已删除");
    }
}
