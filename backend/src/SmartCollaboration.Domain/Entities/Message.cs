using SmartCollaboration.Domain.Enums;

namespace SmartCollaboration.Domain.Entities;

public class Message
{
    public long Id { get; set; }
    public long SenderId { get; set; }
    public long? ReceiverId { get; set; }
    public long? GroupId { get; set; }
    public string Content { get; set; } = null!;
    public MessageContentType ContentType { get; set; } = MessageContentType.Text;
    public bool IsRead { get; set; } = false;
    public DateTime? ReadAt { get; set; }
    public DateTime SentAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User Sender { get; set; } = null!;
    public User? Receiver { get; set; }
}
