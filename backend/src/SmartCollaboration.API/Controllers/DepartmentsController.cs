using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCollaboration.Application.DTOs.Response;
using SmartCollaboration.Application.Interfaces;

namespace SmartCollaboration.API.Controllers;

[ApiController]
[Route("api/v1/departments")]
[Authorize]
public class DepartmentsController : ControllerBase
{
    private readonly IDepartmentService _service;

    public DepartmentsController(IDepartmentService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ApiResponse<List<DepartmentResponse>>> GetTree()
        => await _service.GetTreeAsync();

    [HttpGet("{id}")]
    public async Task<ApiResponse<DepartmentResponse>> GetById(long id)
        => await _service.GetByIdAsync(id);

    [HttpPost]
    public async Task<ApiResponse<DepartmentResponse>> Create([FromBody] CreateDepartmentRequest request)
        => await _service.CreateAsync(request);

    [HttpPut("{id}")]
    public async Task<ApiResponse<DepartmentResponse>> Update(long id, [FromBody] UpdateDepartmentRequest request)
        => await _service.UpdateAsync(id, request);

    [HttpDelete("{id}")]
    public async Task<ApiResponse> Delete(long id)
        => await _service.DeleteAsync(id);
}
