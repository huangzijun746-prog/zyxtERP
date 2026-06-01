using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SmartCollaboration.Application.DTOs.Response;
using SmartCollaboration.Application.Interfaces;
using SmartCollaboration.Domain.Entities;
using SmartCollaboration.Domain.Enums;
using SmartCollaboration.Infrastructure.Data;

namespace SmartCollaboration.Application.Services;

public class NoticeService : INoticeService
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;

    public NoticeService(AppDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<ApiResponse<PageResult<NoticeResponse>>> GetListAsync(NoticeQueryRequest request)
    {
        var query = _db.Notices
            .Include(n => n.Publisher)
            .Include(n => n.Readers)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Keyword))
            query = query.Where(n => n.Title.Contains(request.Keyword) || (n.Summary != null && n.Summary.Contains(request.Keyword)));

        if (request.Type.HasValue)
            query = query.Where(n => (int)n.Type == request.Type.Value);

        if (request.Level.HasValue)
            query = query.Where(n => (int)n.Level == request.Level.Value);

        if (request.PublishScope.HasValue)
            query = query.Where(n => (int)n.PublishScope == request.PublishScope.Value);

        if (request.StartDate.HasValue)
            query = query.Where(n => n.PublishedAt >= request.StartDate.Value);

        if (request.EndDate.HasValue)
            query = query.Where(n => n.PublishedAt <= request.EndDate.Value);

        query = query.OrderByDescending(n => n.IsTop).ThenByDescending(n => n.PublishedAt);

        var total = await query.CountAsync();
        var items = await query
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync();

        var dtos = items.Select(n =>
        {
            var dto = _mapper.Map<NoticeResponse>(n);
            dto.ReaderCount = n.Readers.Count;
            dto.ReadCount = n.Readers.Count(r => r.ReadAt != default);
            return dto;
        }).ToList();

        return ApiResponse<PageResult<NoticeResponse>>.Ok(new PageResult<NoticeResponse>
        {
            Items = dtos,
            Total = total,
            Page = request.Page,
            PageSize = request.PageSize
        });
    }

    public async Task<ApiResponse<NoticeResponse>> GetByIdAsync(long id, long userId)
    {
        var notice = await _db.Notices
            .Include(n => n.Publisher)
            .Include(n => n.Readers)
            .Include(n => n.Scopes)
            .FirstOrDefaultAsync(n => n.Id == id);

        if (notice == null)
            return ApiResponse<NoticeResponse>.Fail(404, "公告不存在");

        if (!await CanUserViewNotice(notice, userId))
            return ApiResponse<NoticeResponse>.Fail(403, "您不在该公告的可见范围内");

        var dto = _mapper.Map<NoticeResponse>(notice);
        dto.ReaderCount = notice.Readers.Count;
        dto.ReadCount = notice.Readers.Count(r => r.ReadAt != default);
        return ApiResponse<NoticeResponse>.Ok(dto);
    }

    public async Task<ApiResponse<NoticeResponse>> CreateAsync(CreateNoticeRequest request, long publisherId)
    {
        var notice = _mapper.Map<Notice>(request);
        notice.PublisherId = publisherId;
        notice.PublishedAt = DateTime.UtcNow;

        if (request.Scopes != null && request.Scopes.Count > 0 && request.PublishScope != (int)PublishScope.AllCompany)
        {
            foreach (var s in request.Scopes)
            {
                notice.Scopes.Add(new NoticeScope
                {
                    NoticeId = notice.Id,
                    TargetType = (ScopeTargetType)s.TargetType,
                    TargetId = s.TargetId
                });
            }
        }

        _db.Notices.Add(notice);
        await _db.SaveChangesAsync();

        return ApiResponse<NoticeResponse>.Ok(_mapper.Map<NoticeResponse>(notice), "公告发布成功");
    }

    public async Task<ApiResponse<NoticeResponse>> UpdateAsync(long id, UpdateNoticeRequest request)
    {
        var notice = await _db.Notices.FindAsync(id);
        if (notice == null)
            return ApiResponse<NoticeResponse>.Fail(404, "公告不存在");

        _mapper.Map(request, notice);
        notice.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return ApiResponse<NoticeResponse>.Ok(_mapper.Map<NoticeResponse>(notice), "公告更新成功");
    }

    public async Task<ApiResponse> DeleteAsync(long id)
    {
        var notice = await _db.Notices.FindAsync(id);
        if (notice == null)
            return ApiResponse.Fail(404, "公告不存在");

        notice.IsDeleted = true;
        notice.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return ApiResponse.Ok("公告已删除");
    }

    public async Task<ApiResponse> MarkAsReadAsync(long id, long userId)
    {
        var notice = await _db.Notices.FindAsync(id);
        if (notice == null)
            return ApiResponse.Fail(404, "公告不存在");

        if (!await CanUserViewNotice(notice, userId))
            return ApiResponse.Fail(403, "您不在该公告的可见范围内");

        var existing = await _db.NoticeReaders
            .FirstOrDefaultAsync(r => r.NoticeId == id && r.UserId == userId);

        if (existing == null)
        {
            _db.NoticeReaders.Add(new NoticeReader
            {
                NoticeId = id,
                UserId = userId,
                ReadAt = DateTime.UtcNow
            });
        }
        else if (existing.ReadAt == default)
        {
            existing.ReadAt = DateTime.UtcNow;
        }

        await _db.SaveChangesAsync();
        return ApiResponse.Ok("已标记为已读");
    }

    public async Task<ApiResponse<List<NoticeReaderResponse>>> GetReadersAsync(long id)
    {
        var notice = await _db.Notices
            .Include(n => n.Readers).ThenInclude(r => r.User)
            .FirstOrDefaultAsync(n => n.Id == id);

        if (notice == null)
            return ApiResponse<List<NoticeReaderResponse>>.Fail(404, "公告不存在");

        var readers = notice.Readers.Select(r => new NoticeReaderResponse
        {
            UserId = r.UserId,
            Username = r.User?.Username,
            Avatar = r.User?.Avatar,
            ReadAt = r.ReadAt
        }).ToList();

        return ApiResponse<List<NoticeReaderResponse>>.Ok(readers);
    }

    public async Task<ApiResponse<List<NoticeResponse>>> GetUnreadAsync(long userId)
    {
        var notices = await _db.Notices
            .Include(n => n.Publisher)
            .Include(n => n.Readers)
            .Include(n => n.Scopes)
            .Where(n => n.PublishedAt != null && !n.Readers.Any(r => r.UserId == userId && r.ReadAt != default))
            .OrderByDescending(n => n.IsTop)
            .ThenByDescending(n => n.PublishedAt)
            .Take(20)
            .ToListAsync();

        var visibleNotices = new List<Notice>();
        foreach (var notice in notices)
        {
            if (await CanUserViewNotice(notice, userId))
                visibleNotices.Add(notice);
        }

        var dtos = visibleNotices.Select(_mapper.Map<NoticeResponse>).ToList();
        return ApiResponse<List<NoticeResponse>>.Ok(dtos);
    }

    private async Task<bool> CanUserViewNotice(Notice notice, long userId)
    {
        if (notice.PublishScope == PublishScope.AllCompany)
            return true;

        var userEmployee = await _db.Employees.FirstOrDefaultAsync(e => e.User != null && e.User.Id == userId && !e.IsDeleted);

        if (notice.PublishScope == PublishScope.SpecificDepartments)
        {
            var scopeDeptIds = notice.Scopes
                .Where(s => s.TargetType == ScopeTargetType.Department)
                .Select(s => s.TargetId)
                .ToHashSet();
            return userEmployee != null && scopeDeptIds.Contains(userEmployee.DepartmentId);
        }

        if (notice.PublishScope == PublishScope.SpecificUsers)
        {
            var scopeUserIds = notice.Scopes
                .Where(s => s.TargetType == ScopeTargetType.User)
                .Select(s => s.TargetId)
                .ToHashSet();
            return scopeUserIds.Contains(userId);
        }

        return true;
    }
}
