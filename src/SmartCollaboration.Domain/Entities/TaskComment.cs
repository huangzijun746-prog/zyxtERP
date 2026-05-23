using SmartCollaboration.Domain.Common;

namespace SmartCollaboration.Domain.Entities;

public class TaskComment : BaseEntity
{
    public long TaskId { get; set; }
    public long UserId { get; set; }
    public string Content { get; set; } = null!;
    public long? ParentId { get; set; }

    public TaskItem Task { get; set; } = null!;
    public User User { get; set; } = null!;
    public TaskComment? Parent { get; set; }
    public ICollection<TaskComment> Replies { get; set; } = new List<TaskComment>();
}
