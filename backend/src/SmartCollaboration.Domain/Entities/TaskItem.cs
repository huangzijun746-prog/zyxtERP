using SmartCollaboration.Domain.Common;
using SmartCollaboration.Domain.Enums;

namespace SmartCollaboration.Domain.Entities;

public class TaskItem : BaseEntity
{
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public long? AssigneeId { get; set; }
    public long ReporterId { get; set; }
    public long? DepartmentId { get; set; }
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public TaskItemStatus Status { get; set; } = TaskItemStatus.Todo;
    public int Progress { get; set; } = 0;
    public DateOnly? StartDate { get; set; }
    public DateOnly? DueDate { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? Tags { get; set; }
    public long? ParentTaskId { get; set; }

    public Employee? Assignee { get; set; }
    public User Reporter { get; set; } = null!;
    public Department? Department { get; set; }
    public TaskItem? ParentTask { get; set; }
    public ICollection<TaskItem> SubTasks { get; set; } = new List<TaskItem>();
    public ICollection<TaskComment> Comments { get; set; } = new List<TaskComment>();
    public ICollection<TaskAttachment> Attachments { get; set; } = new List<TaskAttachment>();
}
