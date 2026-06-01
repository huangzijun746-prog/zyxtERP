namespace SmartCollaboration.Application.Interfaces;

public class TaskQueryRequest
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 15;
    public string? Keyword { get; set; }
    public int? Status { get; set; }
    public int? Priority { get; set; }
    public long? AssigneeId { get; set; }
    public long? DepartmentId { get; set; }
    public bool? MyTasks { get; set; }
}

public class CreateTaskRequest
{
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public long? AssigneeId { get; set; }
    public long? DepartmentId { get; set; }
    public int Priority { get; set; } = 1;
    public DateOnly? StartDate { get; set; }
    public DateOnly? DueDate { get; set; }
    public string? Tags { get; set; }
}

public class UpdateTaskRequest
{
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public long? AssigneeId { get; set; }
    public long? DepartmentId { get; set; }
    public int Priority { get; set; } = 1;
    public DateOnly? StartDate { get; set; }
    public DateOnly? DueDate { get; set; }
    public string? Tags { get; set; }
    public int Status { get; set; }
    public int Progress { get; set; }
}

public class UpdateTaskStatusRequest
{
    public int Status { get; set; }
}

public class CreateTaskCommentRequest
{
    public string Content { get; set; } = null!;
    public long? ParentId { get; set; }
}
