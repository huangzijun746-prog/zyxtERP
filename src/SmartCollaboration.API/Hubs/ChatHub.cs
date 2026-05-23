using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;
using SmartCollaboration.Application.Interfaces;
using SmartCollaboration.Domain.Entities;
using SmartCollaboration.Infrastructure.Data;

namespace SmartCollaboration.API.Hubs;

[Authorize]
public class ChatHub : Hub
{
    private static readonly Dictionary<long, string> OnlineUsers = new();
    private readonly AppDbContext _db;

    public ChatHub(AppDbContext db)
    {
        _db = db;
    }

    public override async Task OnConnectedAsync()
    {
        var userIdStr = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userIdStr != null && long.TryParse(userIdStr, out var userId))
        {
            OnlineUsers[userId] = Context.ConnectionId;
            await Groups.AddToGroupAsync(Context.ConnectionId, $"user_{userId}");
            await Clients.All.SendAsync("UserOnline", userId);
        }
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var userIdStr = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userIdStr != null && long.TryParse(userIdStr, out var userId))
        {
            OnlineUsers.Remove(userId);
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"user_{userId}");
            await Clients.All.SendAsync("UserOffline", userId);
        }
        await base.OnDisconnectedAsync(exception);
    }

    public async Task SendMessage(long receiverId, string content, string contentType = "Text")
    {
        var userIdStr = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userIdStr == null || !long.TryParse(userIdStr, out var senderId)) return;

        var sender = await _db.Users.FindAsync(senderId);
        if (sender == null) return;

        var message = new Message
        {
            SenderId = senderId,
            ReceiverId = receiverId,
            Content = content,
            ContentType = Enum.TryParse<Domain.Enums.MessageContentType>(contentType, out var ct) ? ct : Domain.Enums.MessageContentType.Text,
            SentAt = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow
        };

        _db.Messages.Add(message);
        await _db.SaveChangesAsync();

        var payload = new
        {
            message.Id,
            message.SenderId,
            SenderName = sender.Username,
            SenderAvatar = sender.Avatar,
            message.ReceiverId,
            message.Content,
            ContentType = message.ContentType.ToString(),
            message.IsRead,
            message.SentAt
        };

        await Clients.Group($"user_{receiverId}").SendAsync("ReceiveMessage", payload);
        await Clients.Caller.SendAsync("MessageSent", payload);
    }

    public async Task Typing(long receiverId)
    {
        var userIdStr = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userIdStr == null || !long.TryParse(userIdStr, out var senderId)) return;

        await Clients.Group($"user_{receiverId}").SendAsync("UserTyping", senderId);
    }

    public async Task MarkRead(long messageId)
    {
        var message = await _db.Messages.FindAsync(messageId);
        if (message != null && !message.IsRead)
        {
            message.IsRead = true;
            message.ReadAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            await Clients.Group($"user_{message.SenderId}").SendAsync("MessageRead", messageId);
        }
    }

    public static bool IsOnline(long userId) => OnlineUsers.ContainsKey(userId);
    public static List<long> GetOnlineUsers() => OnlineUsers.Keys.ToList();
}
