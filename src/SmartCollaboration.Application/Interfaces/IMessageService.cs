using SmartCollaboration.Application.DTOs.Response;

namespace SmartCollaboration.Application.Interfaces;

public interface IMessageService
{
    Task<ApiResponse<MessageResponse>> SendMessageAsync(long senderId, SendMessageRequest request);
    Task<ApiResponse<PageResult<MessageResponse>>> GetConversationAsync(long userId, long peerId, int page = 1, int pageSize = 50);
    Task<ApiResponse<List<ConversationResponse>>> GetConversationsAsync(long userId);
    Task MarkAsReadAsync(long messageId);
    Task<ApiResponse<int>> GetUnreadCountAsync(long userId);
}

public class SendMessageRequest
{
    public long? ReceiverId { get; set; }
    public string Content { get; set; } = null!;
    public string ContentType { get; set; } = "Text";
}

public class MessageResponse
{
    public long Id { get; set; }
    public long SenderId { get; set; }
    public string SenderName { get; set; } = "";
    public string? SenderAvatar { get; set; }
    public long? ReceiverId { get; set; }
    public string? ReceiverName { get; set; }
    public string Content { get; set; } = "";
    public string ContentType { get; set; } = "Text";
    public bool IsRead { get; set; }
    public DateTime? ReadAt { get; set; }
    public DateTime SentAt { get; set; }
}

public class ConversationResponse
{
    public long PeerId { get; set; }
    public string PeerName { get; set; } = "";
    public string? PeerAvatar { get; set; }
    public string? LastMessage { get; set; }
    public DateTime LastMessageAt { get; set; }
    public int UnreadCount { get; set; }
}
