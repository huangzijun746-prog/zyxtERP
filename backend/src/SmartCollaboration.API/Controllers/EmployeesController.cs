using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCollaboration.Application.DTOs.Response;
using SmartCollaboration.Application.Interfaces;

namespace SmartCollaboration.API.Controllers;

[ApiController]
[Route("api/v1/employees")]
[Authorize]
public class EmployeesController : ControllerBase
{
    private readonly IEmployeeService _service;

    public EmployeesController(IEmployeeService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ApiResponse<PageResult<EmployeeResponse>>> GetList([FromQuery] EmployeeQueryRequest request)
        => await _service.GetListAsync(request);

    [HttpGet("{id}")]
    public async Task<ApiResponse<EmployeeResponse>> GetById(long id)
        => await _service.GetByIdAsync(id);

    [HttpPost]
    public async Task<ApiResponse<EmployeeResponse>> Create([FromBody] CreateEmployeeRequest request)
        => await _service.CreateAsync(request);

    [HttpPut("{id}")]
    public async Task<ApiResponse<EmployeeResponse>> Update(long id, [FromBody] UpdateEmployeeRequest request)
        => await _service.UpdateAsync(id, request);

    [HttpDelete("{id}")]
    public async Task<ApiResponse> Delete(long id)
        => await _service.DeleteAsync(id);

    // Role assignment
    [HttpGet("{id}/roles")]
    public async Task<ApiResponse<List<RoleInfo>>> GetRoles(long id)
        => await _service.GetRolesAsync(id);

    [HttpPut("{id}/roles")]
    public async Task<ApiResponse> AssignRoles(long id, [FromBody] List<long> roleIds)
        => await _service.AssignRolesAsync(id, roleIds);

    // Excel import/export
    [HttpPost("import")]
    public async Task<ApiResponse<ImportResult>> Import(IFormFile file)
        => await _service.ImportExcelAsync(file);

    [HttpGet("export")]
    public async Task<IActionResult> Export([FromQuery] EmployeeQueryRequest request)
    {
        var bytes = await _service.ExportExcelAsync(request);
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "员工列表.xlsx");
    }
}
