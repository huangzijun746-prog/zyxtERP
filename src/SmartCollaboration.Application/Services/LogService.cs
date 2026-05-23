using Microsoft.EntityFrameworkCore;
using SmartCollaboration.Application.DTOs.Response;
using SmartCollaboration.Application.Interfaces;
using SmartCollaboration.Domain.Entities;
using SmartCollaboration.Infrastructure.Data;

namespace SmartCollaboration.Application.Services;

public class LogService : ILogService
{
    private readonly AppDbContext _db;

    public LogService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ApiResponse<PageResult<OperationLogResponse>>> GetOperationLogsAsync(LogQueryRequest request)
    {
        var query = _db.OperationLogs.AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Module))
            query = query.Where(l => l.Module == request.Module);
        if (!string.IsNullOrWhiteSpace(request.Action))
            query = query.Where(l => l.Action == request.Action);
        if (!string.IsNullOrWhiteSpace(request.Username))
            query = query.Where(l => l.Username != null && l.Username.Contains(request.Username));
        if (request.IsSuccess.HasValue)
            query = query.Where(l => l.IsSuccess == request.IsSuccess.Value);
        if (request.StartTime.HasValue)
            query = query.Where(l => l.CreatedAt >= request.StartTime.Value);
        if (request.EndTime.HasValue)
            query = query.Where(l => l.CreatedAt <= request.EndTime.Value);
        if (!string.IsNullOrWhiteSpace(request.Keyword))
            query = query.Where(l => l.Description != null && l.Description.Contains(request.Keyword)
                || l.RequestUrl != null && l.RequestUrl.Contains(request.Keyword));

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(l => l.CreatedAt)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(l => new OperationLogResponse
            {
                Id = l.Id,
                UserId = l.UserId,
                Username = l.Username,
                Module = l.Module,
                Action = l.Action,
                Description = l.Description,
                TargetType = l.TargetType,
                TargetId = l.TargetId,
                RequestUrl = l.RequestUrl,
                RequestMethod = l.RequestMethod,
                IpAddress = l.IpAddress,
                UserAgent = l.UserAgent,
                ElapsedMs = l.ElapsedMs,
                IsSuccess = l.IsSuccess,
                ErrorMessage = l.ErrorMessage,
                CreatedAt = l.CreatedAt
            })
            .ToListAsync();

        return ApiResponse<PageResult<OperationLogResponse>>.Ok(new PageResult<OperationLogResponse>
        {
            Items = items,
            Total = total,
            Page = request.Page,
            PageSize = request.PageSize
        });
    }

    public async Task<ApiResponse<PageResult<LoginLogResponse>>> GetLoginLogsAsync(LogQueryRequest request)
    {
        var query = _db.LoginLogs.AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Username))
            query = query.Where(l => l.Username != null && l.Username.Contains(request.Username));
        if (request.IsSuccess.HasValue)
            query = query.Where(l => l.IsSuccess == request.IsSuccess.Value);
        if (request.StartTime.HasValue)
            query = query.Where(l => l.CreatedAt >= request.StartTime.Value);
        if (request.EndTime.HasValue)
            query = query.Where(l => l.CreatedAt <= request.EndTime.Value);

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(l => l.CreatedAt)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(l => new LoginLogResponse
            {
                Id = l.Id,
                UserId = l.UserId,
                Username = l.Username,
                LoginType = l.LoginType.ToString(),
                IsSuccess = l.IsSuccess,
                FailReason = l.FailReason,
                IpAddress = l.IpAddress,
                UserAgent = l.UserAgent,
                Location = l.Location,
                CreatedAt = l.CreatedAt
            })
            .ToListAsync();

        return ApiResponse<PageResult<LoginLogResponse>>.Ok(new PageResult<LoginLogResponse>
        {
            Items = items,
            Total = total,
            Page = request.Page,
            PageSize = request.PageSize
        });
    }

    public async Task<ApiResponse<OperationLogResponse>> GetOperationLogByIdAsync(long id)
    {
        var log = await _db.OperationLogs.FindAsync(id);
        if (log == null)
            return ApiResponse<OperationLogResponse>.Fail(404, "日志不存在");

        return ApiResponse<OperationLogResponse>.Ok(new OperationLogResponse
        {
            Id = log.Id,
            UserId = log.UserId,
            Username = log.Username,
            Module = log.Module,
            Action = log.Action,
            Description = log.Description,
            TargetType = log.TargetType,
            TargetId = log.TargetId,
            RequestUrl = log.RequestUrl,
            RequestMethod = log.RequestMethod,
            IpAddress = log.IpAddress,
            UserAgent = log.UserAgent,
            ElapsedMs = log.ElapsedMs,
            IsSuccess = log.IsSuccess,
            ErrorMessage = log.ErrorMessage,
            CreatedAt = log.CreatedAt
        });
    }
}
