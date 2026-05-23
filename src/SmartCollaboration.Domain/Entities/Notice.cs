using SmartCollaboration.Domain.Common;
using SmartCollaboration.Domain.Enums;

namespace SmartCollaboration.Domain.Entities;

public class Notice : BaseEntity
{
    public string Title { get; set; } = null!;
    public string Content { get; set; } = null!;
    public string? Summary { get; set; }
    public long PublisherId { get; set; }
    public NoticeType Type { get; set; } = NoticeType.Notification;
    public NoticeLevel Level { get; set; } = NoticeLevel.Normal;
    public PublishScope PublishScope { get; set; }
    public bool IsTop { get; set; } = false;
    public DateTime? TopExpireAt { get; set; }
    public DateTime? PublishedAt { get; set; }
    public string? Attachments { get; set; }

    public User Publisher { get; set; } = null!;
    public ICollection<NoticeScope> Scopes { get; set; } = new List<NoticeScope>();
    public ICollection<NoticeReader> Readers { get; set; } = new List<NoticeReader>();
}
