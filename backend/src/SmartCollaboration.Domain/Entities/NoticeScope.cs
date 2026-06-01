using SmartCollaboration.Domain.Enums;

namespace SmartCollaboration.Domain.Entities;

public class NoticeScope
{
    public long Id { get; set; }
    public long NoticeId { get; set; }
    public ScopeTargetType TargetType { get; set; }
    public long TargetId { get; set; }

    public Notice Notice { get; set; } = null!;
}
