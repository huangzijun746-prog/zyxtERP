namespace SmartCollaboration.Domain.Entities;

public class NoticeReader
{
    public long Id { get; set; }
    public long NoticeId { get; set; }
    public long UserId { get; set; }
    public DateTime ReadAt { get; set; }

    public Notice Notice { get; set; } = null!;
    public User User { get; set; } = null!;
}
