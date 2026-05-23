using Microsoft.EntityFrameworkCore;
using SmartCollaboration.Application.DTOs.Response;
using SmartCollaboration.Application.Interfaces;
using SmartCollaboration.Domain.Entities;
using SmartCollaboration.Infrastructure.Data;

namespace SmartCollaboration.Application.Services;

public class MessageService : IMessageService
{
    private readonly AppDbContext _db;

    public MessageService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ApiResponse<MessageResponse>> SendMessageAsync(long senderId, SendMessageRequest request)
    {
        var sender = await _db.Users.FindAsync(senderId);
        if (sender == null)
            return ApiResponse<MessageResponse>.Fail(404, "发送者不存在");

        var message = new Message
        {
            SenderId = senderId,
            ReceiverId = request.ReceiverId,
            Content = request.Content,
            ContentType = Enum.TryParse<Domain.Enums.MessageContentType>(request.ContentType, out var ct) ? ct : Domain.Enums.MessageContentType.Text,
            SentAt = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow
        };

        _db.Messages.Add(message);
        await _db.SaveChangesAsync();

        return ApiResponse<MessageResponse>.Ok(new MessageResponse
        {
            Id = message.Id,
            SenderId = message.SenderId,
            SenderName = sender.Username,
            SenderAvatar = sender.Avatar,
            ReceiverId = message.ReceiverId,
            Content = message.Content,
            ContentType = message.ContentType.ToString(),
            IsRead = message.IsRead,
            SentAt = message.SentAt
        }, "发送成功");
    }

    public async Task<ApiResponse<PageResult<MessageResponse>>> GetConversationAsync(long userId, long peerId, int page = 1, int pageSize = 50)
    {
        var query = _db.Messages
            .Where(m => (m.SenderId == userId && m.ReceiverId == peerId)
                     || (m.SenderId == peerId && m.ReceiverId == userId));

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(m => m.SentAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(m => new MessageResponse
            {
                Id = m.Id,
                SenderId = m.SenderId,
                SenderName = m.Sender.Username,
                SenderAvatar = m.Sender.Avatar,
                ReceiverId = m.ReceiverId,
                ReceiverName = m.Receiver != null ? m.Receiver.Username : null,
                Content = m.Content,
                ContentType = m.ContentType.ToString(),
                IsRead = m.IsRead,
                ReadAt = m.ReadAt,
                SentAt = m.SentAt
            })
            .ToListAsync();

        return ApiResponse<PageResult<MessageResponse>>.Ok(new PageResult<MessageResponse>
        {
            Items = items.OrderBy(m => m.SentAt).ToList(),
            Total = total,
            Page = page,
            PageSize = pageSize
        });
    }

    public async Task<ApiResponse<List<ConversationResponse>>> GetConversationsAsync(long userId)
    {
        var sentTo = await _db.Messages
            .Where(m => m.SenderId == userId && m.ReceiverId != null)
            .GroupBy(m => m.ReceiverId!.Value)
            .Select(g => new
            {
                PeerId = g.Key,
                LastMessageAt = g.Max(m => m.SentAt),
                LastMessage = g.OrderByDescending(m => m.SentAt).First().Content
            })
            .ToListAsync();

        var receivedFrom = await _db.Messages
            .Where(m => m.ReceiverId == userId)
            .GroupBy(m => m.SenderId)
            .Select(g => new
            {
                PeerId = g.Key,
                LastMessageAt = g.Max(m => m.SentAt),
                LastMessage = g.OrderByDescending(m => m.SentAt).First().Content,
                Unread = g.Count(m => !m.IsRead)
            })
            .ToListAsync();

        var dict = new Dictionary<long, (DateTime LastMessageAt, string LastMessage, int Unread)>();

        foreach (var s in sentTo)
            dict[s.PeerId] = (s.LastMessageAt, s.LastMessage, 0);

        foreach (var r in receivedFrom)
        {
            if (dict.TryGetValue(r.PeerId, out var existing))
            {
                var betterTime = existing.LastMessageAt > r.LastMessageAt ? existing.LastMessageAt : r.LastMessageAt;
                var betterMsg = existing.LastMessageAt > r.LastMessageAt ? existing.LastMessage : r.LastMessage;
                dict[r.PeerId] = (betterTime, betterMsg, r.Unread);
            }
            else
            {
                dict[r.PeerId] = (r.LastMessageAt, r.LastMessage, r.Unread);
            }
        }

        var merged = dict
            .Select(kv => new { PeerId = kv.Key, kv.Value.LastMessageAt, kv.Value.LastMessage, kv.Value.Unread })
            .OrderByDescending(x => x.LastMessageAt)
            .ToList();

        var peerIds = merged.Select(x => x.PeerId).ToList();
        var users = await _db.Users.Where(u => peerIds.Contains(u.Id)).ToDictionaryAsync(u => u.Id);

        var result = merged.Select(x =>
        {
            users.TryGetValue(x.PeerId, out var user);
            return new ConversationResponse
            {
                PeerId = x.PeerId,
                PeerName = user?.Username ?? "未知用户",
                PeerAvatar = user?.Avatar,
                LastMessage = x.LastMessage,
                LastMessageAt = x.LastMessageAt,
                UnreadCount = x.Unread
            };
        }).ToList();

        return ApiResponse<List<ConversationResponse>>.Ok(result);
    }

    public async Task MarkAsReadAsync(long messageId)
    {
        var message = await _db.Messages.FindAsync(messageId);
        if (message != null && !message.IsRead)
        {
            message.IsRead = true;
            message.ReadAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
        }
    }

    public async Task<ApiResponse<int>> GetUnreadCountAsync(long userId)
    {
        var count = await _db.Messages
            .CountAsync(m => m.ReceiverId == userId && !m.IsRead);
        return ApiResponse<int>.Ok(count);
    }
}
