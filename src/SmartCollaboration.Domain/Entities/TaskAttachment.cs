using SmartCollaboration.Domain.Common;

namespace SmartCollaboration.Domain.Entities;

public class TaskAttachment : BaseEntity
{
    public long TaskId { get; set; }
    public string FileName { get; set; } = null!;
    public string FilePath { get; set; } = null!;
    public long FileSize { get; set; }
    public string? ContentType { get; set; }

    public TaskItem Task { get; set; } = null!;
}
