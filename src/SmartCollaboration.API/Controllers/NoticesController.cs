using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using SmartCollaboration.API.Hubs;
using SmartCollaboration.Application.DTOs.Response;
using SmartCollaboration.Application.Interfaces;

namespace SmartCollaboration.API.Controllers;

[ApiController]
[Route("api/v1/notices")]
[Authorize]
public class NoticesController : ControllerBase
{
    private readonly INoticeService _service;
    private readonly IHubContext<NotificationHub> _hubContext;

    public NoticesController(INoticeService service, IHubContext<NotificationHub> hubContext)
    {
        _service = service;
        _hubContext = hubContext;
    }

    private long CurrentUserId => long.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    [HttpGet]
    public async Task<ApiResponse<PageResult<NoticeResponse>>> GetList([FromQuery] NoticeQueryRequest request)
        => await _service.GetListAsync(request);

    [HttpGet("{id}")]
    public async Task<ApiResponse<NoticeResponse>> GetById(long id)
        => await _service.GetByIdAsync(id, CurrentUserId);

    [HttpPost]
    public async Task<ApiResponse<NoticeResponse>> Create([FromBody] CreateNoticeRequest request)
    {
        var result = await _service.CreateAsync(request, CurrentUserId);
        if (result.Code == 200 && result.Data != null)
        {
            await _hubContext.Clients.All.SendAsync("NewNotice", new
            {
                result.Data.Id,
                result.Data.Title,
                result.Data.Summary,
                result.Data.Level,
                result.Data.PublishScope
            });
        }
        return result;
    }

    [HttpPut("{id}")]
    public async Task<ApiResponse<NoticeResponse>> Update(long id, [FromBody] UpdateNoticeRequest request)
        => await _service.UpdateAsync(id, request);

    [HttpDelete("{id}")]
    public async Task<ApiResponse> Delete(long id)
        => await _service.DeleteAsync(id);

    [HttpPut("{id}/read")]
    public async Task<ApiResponse> MarkAsRead(long id)
        => await _service.MarkAsReadAsync(id, CurrentUserId);

    [HttpGet("{id}/readers")]
    public async Task<ApiResponse<List<NoticeReaderResponse>>> GetReaders(long id)
        => await _service.GetReadersAsync(id);

    [HttpGet("unread")]
    public async Task<ApiResponse<List<NoticeResponse>>> GetUnread()
        => await _service.GetUnreadAsync(CurrentUserId);
}
