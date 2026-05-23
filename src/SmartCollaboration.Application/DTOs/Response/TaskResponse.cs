namespace SmartCollaboration.Application.DTOs.Response;

public class TaskResponse
{
    public long Id { get; set; }
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public long? AssigneeId { get; set; }
    public string? AssigneeName { get; set; }
    public string? AssigneeAvatar { get; set; }
    public long ReporterId { get; set; }
    public string? ReporterName { get; set; }
    public long? DepartmentId { get; set; }
    public string? DepartmentName { get; set; }
    public int Priority { get; set; }
    public int Status { get; set; }
    public int Progress { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? DueDate { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? Tags { get; set; }
    public int CommentCount { get; set; }
    public long? ParentTaskId { get; set; }
    public List<TaskResponse> SubTasks { get; set; } = [];
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class TaskCommentResponse
{
    public long Id { get; set; }
    public long TaskId { get; set; }
    public long UserId { get; set; }
    public string? Username { get; set; }
    public string? Avatar { get; set; }
    public string Content { get; set; } = null!;
    public long? ParentId { get; set; }
    public List<TaskCommentResponse> Replies { get; set; } = [];
    public DateTime CreatedAt { get; set; }
}
