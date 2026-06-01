using SmartCollaboration.Application.DTOs.Response;
using SmartCollaboration.Application.Interfaces;

namespace SmartCollaboration.Application.Interfaces;

public interface ITaskService
{
    Task<ApiResponse<PageResult<TaskResponse>>> GetListAsync(TaskQueryRequest request);
    Task<ApiResponse<TaskResponse>> GetByIdAsync(long id);
    Task<ApiResponse<TaskResponse>> CreateAsync(CreateTaskRequest request, long reporterId);
    Task<ApiResponse<TaskResponse>> UpdateAsync(long id, UpdateTaskRequest request);
    Task<ApiResponse> DeleteAsync(long id);
    Task<ApiResponse<TaskResponse>> UpdateStatusAsync(long id, UpdateTaskStatusRequest request);
    Task<ApiResponse<TaskCommentResponse>> AddCommentAsync(long taskId, CreateTaskCommentRequest request, long userId);
    Task<ApiResponse<List<TaskCommentResponse>>> GetCommentsAsync(long taskId);
    Task<ApiResponse<List<TaskResponse>>> GetMyTasksAsync(long userId);
}
