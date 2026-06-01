using SmartCollaboration.Application.DTOs.Response;

namespace SmartCollaboration.Application.Interfaces;

public interface INoticeService
{
    Task<ApiResponse<PageResult<NoticeResponse>>> GetListAsync(NoticeQueryRequest request);
    Task<ApiResponse<NoticeResponse>> GetByIdAsync(long id, long userId);
    Task<ApiResponse<NoticeResponse>> CreateAsync(CreateNoticeRequest request, long publisherId);
    Task<ApiResponse<NoticeResponse>> UpdateAsync(long id, UpdateNoticeRequest request);
    Task<ApiResponse> DeleteAsync(long id);
    Task<ApiResponse> MarkAsReadAsync(long id, long userId);
    Task<ApiResponse<List<NoticeReaderResponse>>> GetReadersAsync(long id);
    Task<ApiResponse<List<NoticeResponse>>> GetUnreadAsync(long userId);
}

public class NoticeQueryRequest
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 15;
    public string? Keyword { get; set; }
    public int? Type { get; set; }
    public int? Level { get; set; }
    public int? PublishScope { get; set; }
    public bool? IsTop { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}

public class CreateNoticeRequest
{
    public string Title { get; set; } = null!;
    public string Content { get; set; } = null!;
    public string? Summary { get; set; }
    public int Type { get; set; } = 0;
    public int Level { get; set; } = 0;
    public int PublishScope { get; set; }
    public bool IsTop { get; set; } = false;
    public DateTime? TopExpireAt { get; set; }
    public string? Attachments { get; set; }
    public List<NoticeScopeDto>? Scopes { get; set; }
}

public class UpdateNoticeRequest
{
    public string Title { get; set; } = null!;
    public string Content { get; set; } = null!;
    public string? Summary { get; set; }
    public int Type { get; set; } = 0;
    public int Level { get; set; } = 0;
    public bool IsTop { get; set; } = false;
    public DateTime? TopExpireAt { get; set; }
    public string? Attachments { get; set; }
}

public class NoticeScopeDto
{
    public int TargetType { get; set; }
    public long TargetId { get; set; }
}

public class NoticeResponse
{
    public long Id { get; set; }
    public string Title { get; set; } = null!;
    public string Content { get; set; } = null!;
    public string? Summary { get; set; }
    public long PublisherId { get; set; }
    public string? PublisherName { get; set; }
    public int Type { get; set; }
    public int Level { get; set; }
    public int PublishScope { get; set; }
    public bool IsTop { get; set; }
    public DateTime? TopExpireAt { get; set; }
    public DateTime? PublishedAt { get; set; }
    public string? Attachments { get; set; }
    public int ReaderCount { get; set; }
    public int ReadCount { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class NoticeReaderResponse
{
    public long UserId { get; set; }
    public string? Username { get; set; }
    public string? Avatar { get; set; }
    public DateTime? ReadAt { get; set; }
}
