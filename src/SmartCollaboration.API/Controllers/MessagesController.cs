using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCollaboration.Application.DTOs.Response;
using SmartCollaboration.Application.Interfaces;
using System.Security.Claims;

namespace SmartCollaboration.API.Controllers;

[ApiController]
[Route("api/v1/messages")]
[Authorize]
public class MessagesController : ControllerBase
{
    private readonly IMessageService _service;

    public MessagesController(IMessageService service)
    {
        _service = service;
    }

    private long CurrentUserId => long.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    [HttpPost]
    public async Task<ApiResponse<MessageResponse>> Send([FromBody] SendMessageRequest request)
        => await _service.SendMessageAsync(CurrentUserId, request);

    [HttpGet("conversation/{peerId}")]
    public async Task<ApiResponse<PageResult<MessageResponse>>> GetConversation(long peerId, [FromQuery] int page = 1, [FromQuery] int pageSize = 50)
        => await _service.GetConversationAsync(CurrentUserId, peerId, page, pageSize);

    [HttpGet("conversations")]
    public async Task<ApiResponse<List<ConversationResponse>>> GetConversations()
        => await _service.GetConversationsAsync(CurrentUserId);

    [HttpPut("{messageId}/read")]
    public async Task<ApiResponse> MarkRead(long messageId)
    {
        await _service.MarkAsReadAsync(messageId);
        return ApiResponse.Ok();
    }

    [HttpGet("unread-count")]
    public async Task<ApiResponse<int>> GetUnreadCount()
        => await _service.GetUnreadCountAsync(CurrentUserId);
}
