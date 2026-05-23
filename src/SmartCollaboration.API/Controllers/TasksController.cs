using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCollaboration.Application.DTOs.Response;
using SmartCollaboration.Application.Interfaces;

namespace SmartCollaboration.API.Controllers;

[ApiController]
[Route("api/v1/tasks")]
[Authorize]
public class TasksController : ControllerBase
{
    private readonly ITaskService _service;

    public TasksController(ITaskService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ApiResponse<PageResult<TaskResponse>>> GetList([FromQuery] TaskQueryRequest request)
        => await _service.GetListAsync(request);

    [HttpGet("{id}")]
    public async Task<ApiResponse<TaskResponse>> GetById(long id)
        => await _service.GetByIdAsync(id);

    [HttpPost]
    public async Task<ApiResponse<TaskResponse>> Create([FromBody] CreateTaskRequest request)
    {
        var reporterId = long.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        return await _service.CreateAsync(request, reporterId);
    }

    [HttpPut("{id}")]
    public async Task<ApiResponse<TaskResponse>> Update(long id, [FromBody] UpdateTaskRequest request)
        => await _service.UpdateAsync(id, request);

    [HttpDelete("{id}")]
    public async Task<ApiResponse> Delete(long id)
        => await _service.DeleteAsync(id);

    [HttpPut("{id}/status")]
    public async Task<ApiResponse<TaskResponse>> UpdateStatus(long id, [FromBody] UpdateTaskStatusRequest request)
        => await _service.UpdateStatusAsync(id, request);

    [HttpPost("{id}/comments")]
    public async Task<ApiResponse<TaskCommentResponse>> AddComment(long id, [FromBody] CreateTaskCommentRequest request)
    {
        var userId = long.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        return await _service.AddCommentAsync(id, request, userId);
    }

    [HttpGet("{id}/comments")]
    public async Task<ApiResponse<List<TaskCommentResponse>>> GetComments(long id)
        => await _service.GetCommentsAsync(id);

    [HttpGet("my-tasks")]
    public async Task<ApiResponse<List<TaskResponse>>> GetMyTasks()
    {
        var userId = long.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        return await _service.GetMyTasksAsync(userId);
    }
}
