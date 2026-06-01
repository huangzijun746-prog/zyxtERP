using Microsoft.EntityFrameworkCore;
using SmartCollaboration.Application.DTOs.Response;
using SmartCollaboration.Application.Interfaces;
using SmartCollaboration.Domain.Entities;
using SmartCollaboration.Domain.Enums;
using SmartCollaboration.Infrastructure.Data;

namespace SmartCollaboration.Application.Services;

public class TaskService : ITaskService
{
    private readonly AppDbContext _db;

    public TaskService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ApiResponse<PageResult<TaskResponse>>> GetListAsync(TaskQueryRequest request)
    {
        if (request.Page < 1) request.Page = 1;
        if (request.PageSize < 1 || request.PageSize > 100) request.PageSize = 20;

        var query = _db.Tasks
            .Include(t => t.Assignee)
            .Include(t => t.Reporter)
            .Include(t => t.Department)
            .Include(t => t.Comments)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Keyword))
        {
            var kw = request.Keyword.Trim();
            query = query.Where(t => t.Title.Contains(kw) || (t.Description != null && t.Description.Contains(kw)));
        }

        if (request.Status.HasValue)
            query = query.Where(t => (int)t.Status == request.Status.Value);

        if (request.Priority.HasValue)
            query = query.Where(t => (int)t.Priority == request.Priority.Value);

        if (request.AssigneeId.HasValue)
            query = query.Where(t => t.AssigneeId == request.AssigneeId.Value);

        if (request.DepartmentId.HasValue)
        {
            var deptIds = await GetDepartmentAndChildrenIds(request.DepartmentId.Value);
            query = query.Where(t => t.DepartmentId.HasValue && deptIds.Contains(t.DepartmentId.Value));
        }

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(t => t.CreatedAt)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync();

        var dtos = items.Select(MapToResponse).ToList();

        return ApiResponse<PageResult<TaskResponse>>.Ok(new PageResult<TaskResponse>
        {
            Items = dtos,
            Total = total,
            Page = request.Page,
            PageSize = request.PageSize
        });
    }

    public async Task<ApiResponse<TaskResponse>> GetByIdAsync(long id)
    {
        var task = await _db.Tasks
            .Include(t => t.Assignee)
            .Include(t => t.Reporter)
            .Include(t => t.Department)
            .Include(t => t.Comments)
            .Include(t => t.SubTasks).ThenInclude(st => st.Assignee)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (task == null)
            return ApiResponse<TaskResponse>.Fail(404, "任务不存在");

        return ApiResponse<TaskResponse>.Ok(MapToResponse(task));
    }

    public async Task<ApiResponse<TaskResponse>> CreateAsync(CreateTaskRequest request, long reporterId)
    {
        var task = new TaskItem
        {
            Title = request.Title,
            Description = request.Description,
            AssigneeId = request.AssigneeId,
            ReporterId = reporterId,
            DepartmentId = request.DepartmentId,
            Priority = (TaskPriority)request.Priority,
            Status = TaskItemStatus.Todo,
            Progress = 0,
            StartDate = request.StartDate,
            DueDate = request.DueDate,
            Tags = request.Tags,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _db.Tasks.Add(task);
        await _db.SaveChangesAsync();

        task = await _db.Tasks
            .Include(t => t.Assignee)
            .Include(t => t.Reporter)
            .Include(t => t.Department)
            .Include(t => t.Comments)
            .FirstAsync(t => t.Id == task.Id);

        return ApiResponse<TaskResponse>.Ok(MapToResponse(task), "任务创建成功");
    }

    public async Task<ApiResponse<TaskResponse>> UpdateAsync(long id, UpdateTaskRequest request)
    {
        var task = await _db.Tasks.FindAsync(id);
        if (task == null)
            return ApiResponse<TaskResponse>.Fail(404, "任务不存在");

        task.Title = request.Title;
        task.Description = request.Description;
        task.AssigneeId = request.AssigneeId;
        task.DepartmentId = request.DepartmentId;
        task.Priority = (TaskPriority)request.Priority;
        task.StartDate = request.StartDate;
        task.DueDate = request.DueDate;
        task.Tags = request.Tags;
        task.Status = (TaskItemStatus)request.Status;
        task.Progress = request.Progress;

        if (request.Status == (int)TaskItemStatus.Completed && task.CompletedAt == null)
            task.CompletedAt = DateTime.UtcNow;

        task.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        task = await _db.Tasks
            .Include(t => t.Assignee)
            .Include(t => t.Reporter)
            .Include(t => t.Department)
            .Include(t => t.Comments)
            .FirstAsync(t => t.Id == task.Id);

        return ApiResponse<TaskResponse>.Ok(MapToResponse(task), "任务更新成功");
    }

    public async Task<ApiResponse> DeleteAsync(long id)
    {
        var task = await _db.Tasks.FindAsync(id);
        if (task == null)
            return ApiResponse.Fail(404, "任务不存在");

        task.IsDeleted = true;
        task.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return ApiResponse.Ok("任务已删除");
    }

    public async Task<ApiResponse<TaskResponse>> UpdateStatusAsync(long id, UpdateTaskStatusRequest request)
    {
        var task = await _db.Tasks
            .Include(t => t.Assignee)
            .Include(t => t.Reporter)
            .Include(t => t.Department)
            .Include(t => t.Comments)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (task == null)
            return ApiResponse<TaskResponse>.Fail(404, "任务不存在");

        task.Status = (TaskItemStatus)request.Status;
        task.Progress = request.Status switch
        {
            2 => 100, // Completed
            1 => task.Progress == 0 ? 50 : task.Progress,
            _ => task.Progress
        };

        if (request.Status == (int)TaskItemStatus.Completed)
            task.CompletedAt = DateTime.UtcNow;

        task.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return ApiResponse<TaskResponse>.Ok(MapToResponse(task), "状态更新成功");
    }

    public async Task<ApiResponse<TaskCommentResponse>> AddCommentAsync(long taskId, CreateTaskCommentRequest request, long userId)
    {
        if (!await _db.Tasks.AnyAsync(t => t.Id == taskId))
            return ApiResponse<TaskCommentResponse>.Fail(404, "任务不存在");

        var comment = new TaskComment
        {
            TaskId = taskId,
            UserId = userId,
            Content = request.Content,
            ParentId = request.ParentId,
            CreatedAt = DateTime.UtcNow
        };

        _db.TaskComments.Add(comment);
        await _db.SaveChangesAsync();

        var user = await _db.Users.FindAsync(userId);
        return ApiResponse<TaskCommentResponse>.Ok(new TaskCommentResponse
        {
            Id = comment.Id,
            TaskId = comment.TaskId,
            UserId = comment.UserId,
            Username = user?.Username,
            Avatar = user?.Avatar,
            Content = comment.Content,
            ParentId = comment.ParentId,
            CreatedAt = comment.CreatedAt
        }, "评论添加成功");
    }

    public async Task<ApiResponse<List<TaskCommentResponse>>> GetCommentsAsync(long taskId)
    {
        var comments = await _db.TaskComments
            .Include(c => c.User)
            .Where(c => c.TaskId == taskId)
            .OrderBy(c => c.CreatedAt)
            .ToListAsync();

        var roots = comments.Where(c => c.ParentId == null).ToList();
        var dtos = roots.Select(c => MapCommentToTree(c, comments)).ToList();

        return ApiResponse<List<TaskCommentResponse>>.Ok(dtos);
    }

    public async Task<ApiResponse<List<TaskResponse>>> GetMyTasksAsync(long userId)
    {
        var tasks = await _db.Tasks
            .Include(t => t.Assignee)
            .Include(t => t.Reporter)
            .Include(t => t.Department)
            .Include(t => t.Comments)
            .Where(t => t.AssigneeId == userId || t.ReporterId == userId)
            .OrderByDescending(t => t.CreatedAt)
            .Take(50)
            .ToListAsync();

        return ApiResponse<List<TaskResponse>>.Ok(tasks.Select(MapToResponse).ToList());
    }

    private static TaskResponse MapToResponse(TaskItem t) => new()
    {
        Id = t.Id,
        Title = t.Title,
        Description = t.Description,
        AssigneeId = t.AssigneeId,
        AssigneeName = t.Assignee?.Name,
        AssigneeAvatar = t.Assignee?.Avatar,
        ReporterId = t.ReporterId,
        ReporterName = t.Reporter?.Username,
        DepartmentId = t.DepartmentId,
        DepartmentName = t.Department?.Name,
        Priority = (int)t.Priority,
        Status = (int)t.Status,
        Progress = t.Progress,
        StartDate = t.StartDate,
        DueDate = t.DueDate,
        CompletedAt = t.CompletedAt,
        Tags = t.Tags,
        CommentCount = t.Comments.Count,
        ParentTaskId = t.ParentTaskId,
        SubTasks = t.SubTasks.Select(MapToResponse).ToList(),
        CreatedAt = t.CreatedAt,
        UpdatedAt = t.UpdatedAt
    };

    private static TaskCommentResponse MapCommentToTree(TaskComment comment, List<TaskComment> all)
    {
        var dto = new TaskCommentResponse
        {
            Id = comment.Id,
            TaskId = comment.TaskId,
            UserId = comment.UserId,
            Username = comment.User?.Username,
            Avatar = comment.User?.Avatar,
            Content = comment.Content,
            ParentId = comment.ParentId,
            CreatedAt = comment.CreatedAt
        };

        var children = all.Where(c => c.ParentId == comment.Id).ToList();
        foreach (var child in children)
            dto.Replies.Add(MapCommentToTree(child, all));

        return dto;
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
}
