using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using SmartCollaboration.Application.DTOs.Response;
using SmartCollaboration.Application.Interfaces;
using SmartCollaboration.Domain.Entities;
using SmartCollaboration.Domain.Enums;
using SmartCollaboration.Infrastructure.Data;
using SmartCollaboration.Infrastructure.Services;

namespace SmartCollaboration.Application.Services;

public class FileService : IFileService
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;
    private readonly IFileStorageService _storage;

    public FileService(AppDbContext db, IMapper mapper, IFileStorageService storage)
    {
        _db = db;
        _mapper = mapper;
        _storage = storage;
    }

    public async Task<ApiResponse<PageResult<FileResponse>>> GetListAsync(FileQueryRequest request)
    {
        var query = _db.Files
            .Include(f => f.Uploader)
            .Include(f => f.Folder)
            .Include(f => f.Versions)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Keyword))
            query = query.Where(f => f.FileName.Contains(request.Keyword));

        if (request.FolderId.HasValue)
            query = query.Where(f => f.FolderId == request.FolderId.Value);

        query = query.OrderByDescending(f => f.CreatedAt);

        var total = await query.CountAsync();
        var items = await query
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync();

        var dtos = items.Select(f =>
        {
            var dto = MapFileResponse(f);
            return dto;
        }).ToList();

        return ApiResponse<PageResult<FileResponse>>.Ok(new PageResult<FileResponse>
        {
            Items = dtos,
            Total = total,
            Page = request.Page,
            PageSize = request.PageSize
        });
    }

    public async Task<ApiResponse<FileResponse>> GetByIdAsync(long id)
    {
        var file = await _db.Files
            .Include(f => f.Uploader)
            .Include(f => f.Folder)
            .Include(f => f.Versions)
            .FirstOrDefaultAsync(f => f.Id == id);

        if (file == null)
            return ApiResponse<FileResponse>.Fail(404, "文件不存在");

        return ApiResponse<FileResponse>.Ok(MapFileResponse(file));
    }

    public async Task<ApiResponse<FileResponse>> UploadAsync(IFormFile file, long? folderId, long uploaderId)
    {
        if (file.Length == 0)
            return ApiResponse<FileResponse>.Fail(400, "文件为空");

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        var maxSize = 100 * 1024 * 1024; // 100MB
        if (file.Length > maxSize)
            return ApiResponse<FileResponse>.Fail(400, "文件大小不能超过100MB");

        using var stream = file.OpenReadStream();
        var storedPath = await _storage.SaveAsync(file.FileName, stream);

        var entity = new FileEntity
        {
            FileName = file.FileName,
            StoredName = Path.GetFileName(storedPath),
            FilePath = storedPath,
            FileSize = file.Length,
            ContentType = file.ContentType,
            Extension = extension,
            FolderId = folderId,
            UploaderId = uploaderId
        };

        _db.Files.Add(entity);

        _db.FileVersions.Add(new FileVersion
        {
            FileId = entity.Id,
            VersionNumber = 1,
            FilePath = storedPath,
            FileSize = file.Length,
            UploaderId = uploaderId,
            CreatedAt = DateTime.UtcNow
        });

        await _db.SaveChangesAsync();

        return ApiResponse<FileResponse>.Ok(MapFileResponse(entity), "上传成功");
    }

    public Task<ApiResponse<FileUploadProgress>> UploadChunkAsync(UploadChunkRequest request, long uploaderId)
    {
        return Task.FromResult(ApiResponse<FileUploadProgress>.Fail(400, "分片上传需直接在控制器处理"));
    }

    public async Task<ApiResponse<FileResponse>> CompleteChunkUploadAsync(CompleteChunkUploadRequest request, long uploaderId)
    {
        // Merge chunks
        var chunks = Directory.GetFiles(
            Path.Combine(Directory.GetCurrentDirectory(), "uploads", "temp", request.UploadId));

        var storedPath = await _storage.MergeChunksAsync(
            request.UploadId, request.FileName, chunks.Length);

        var fullPath = _storage.GetFullPath(storedPath);
        var fileInfo = new FileInfo(fullPath);
        var extension = Path.GetExtension(request.FileName).ToLowerInvariant();

        var entity = new FileEntity
        {
            FileName = request.FileName,
            StoredName = Path.GetFileName(storedPath),
            FilePath = storedPath,
            FileSize = fileInfo.Length,
            ContentType = GetContentType(extension),
            Extension = extension,
            FolderId = request.FolderId,
            UploaderId = uploaderId
        };

        _db.Files.Add(entity);

        _db.FileVersions.Add(new FileVersion
        {
            FileId = entity.Id,
            VersionNumber = 1,
            FilePath = storedPath,
            FileSize = fileInfo.Length,
            UploaderId = uploaderId,
            CreatedAt = DateTime.UtcNow
        });

        await _db.SaveChangesAsync();

        return ApiResponse<FileResponse>.Ok(MapFileResponse(entity), "上传完成");
    }

    public async Task<ApiResponse<byte[]>> DownloadAsync(long id)
    {
        var file = await _db.Files.FindAsync(id);
        if (file == null)
            return ApiResponse<byte[]>.Fail(404, "文件不存在");

        file.DownloadCount++;
        await _db.SaveChangesAsync();

        var data = await _storage.ReadAsync(file.FilePath);
        return ApiResponse<byte[]>.Ok(data);
    }

    public async Task<ApiResponse<byte[]>> PreviewAsync(long id)
    {
        var file = await _db.Files.FindAsync(id);
        if (file == null)
            return ApiResponse<byte[]>.Fail(404, "文件不存在");

        var extension = file.Extension?.ToLowerInvariant() ?? "";
        var previewExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp", ".svg", ".pdf", ".txt", ".md", ".json", ".xml", ".csv", ".html", ".css", ".js", ".ts" };

        if (!previewExtensions.Contains(extension))
            return ApiResponse<byte[]>.Fail(400, "该文件类型不支持预览");

        var data = await _storage.ReadAsync(file.FilePath);
        return ApiResponse<byte[]>.Ok(data);
    }

    public async Task<ApiResponse> DeleteAsync(long id)
    {
        var file = await _db.Files
            .Include(f => f.Versions)
            .FirstOrDefaultAsync(f => f.Id == id);

        if (file == null)
            return ApiResponse.Fail(404, "文件不存在");

        foreach (var version in file.Versions)
        {
            try { await _storage.DeleteAsync(version.FilePath); } catch { }
        }

        file.IsDeleted = true;
        file.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return ApiResponse.Ok("文件已删除");
    }

    public async Task<ApiResponse<List<FileVersionResponse>>> GetVersionsAsync(long id)
    {
        var versions = await _db.FileVersions
            .Include(v => v.Uploader)
            .Where(v => v.FileId == id)
            .OrderByDescending(v => v.VersionNumber)
            .ToListAsync();

        var dtos = versions.Select(v => new FileVersionResponse
        {
            Id = v.Id,
            VersionNumber = v.VersionNumber,
            FileSize = v.FileSize,
            UploaderId = v.UploaderId,
            UploaderName = v.Uploader?.Username,
            Comment = v.Comment,
            FileSizeDisplay = FormatFileSize(v.FileSize),
            CreatedAt = v.CreatedAt
        }).ToList();

        return ApiResponse<List<FileVersionResponse>>.Ok(dtos);
    }

    public async Task<ApiResponse<FolderResponse>> CreateFolderAsync(CreateFolderRequest request)
    {
        var folder = new Folder
        {
            Name = request.Name,
            ParentId = request.ParentId,
            OwnerType = (FolderOwnerType)request.OwnerType,
            OwnerId = request.OwnerId
        };

        _db.Folders.Add(folder);
        await _db.SaveChangesAsync();

        return ApiResponse<FolderResponse>.Ok(MapFolderResponse(folder), "文件夹创建成功");
    }

    public async Task<ApiResponse<FolderResponse>> UpdateFolderAsync(long id, UpdateFolderRequest request)
    {
        var folder = await _db.Folders.FindAsync(id);
        if (folder == null)
            return ApiResponse<FolderResponse>.Fail(404, "文件夹不存在");

        folder.Name = request.Name;
        folder.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return ApiResponse<FolderResponse>.Ok(MapFolderResponse(folder), "文件夹已重命名");
    }

    public async Task<ApiResponse> DeleteFolderAsync(long id)
    {
        var folder = await _db.Folders
            .Include(f => f.Children)
            .Include(f => f.Files)
            .FirstOrDefaultAsync(f => f.Id == id);

        if (folder == null)
            return ApiResponse.Fail(404, "文件夹不存在");

        if (folder.Children.Any(c => !c.IsDeleted))
            return ApiResponse.Fail(400, "该文件夹下存在子文件夹，无法删除");

        if (folder.Files.Any(f => !f.IsDeleted))
            return ApiResponse.Fail(400, "该文件夹下存在文件，无法删除");

        folder.IsDeleted = true;
        folder.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return ApiResponse.Ok("文件夹已删除");
    }

    public async Task<ApiResponse<List<FolderResponse>>> GetFoldersAsync(FolderQueryRequest request)
    {
        var query = _db.Folders
            .Include(f => f.Files)
            .Include(f => f.Children)
            .AsQueryable();

        if (request.OwnerType.HasValue)
            query = query.Where(f => (int)f.OwnerType == request.OwnerType.Value);

        if (request.OwnerId.HasValue)
            query = query.Where(f => f.OwnerId == request.OwnerId.Value);

        if (request.ParentId.HasValue)
            query = query.Where(f => f.ParentId == request.ParentId.Value);
        else
            query = query.Where(f => f.ParentId == null);

        var folders = await query.OrderBy(f => f.CreatedAt).ToListAsync();

        var tree = folders
            .Where(f => !request.ParentId.HasValue || f.ParentId == request.ParentId.Value)
            .Select(MapFolderResponse)
            .ToList();

        return ApiResponse<List<FolderResponse>>.Ok(tree);
    }

    private FileResponse MapFileResponse(FileEntity f) => new()
    {
        Id = f.Id,
        FileName = f.FileName,
        StoredName = f.StoredName,
        FileSize = f.FileSize,
        ContentType = f.ContentType,
        Extension = f.Extension,
        FolderId = f.FolderId,
        FolderName = f.Folder?.Name,
        UploaderId = f.UploaderId,
        UploaderName = f.Uploader?.Username,
        IsPublic = f.IsPublic,
        DownloadCount = f.DownloadCount,
        MD5Hash = f.MD5Hash,
        VersionCount = f.Versions?.Count ?? 0,
        FileSizeDisplay = FormatFileSize(f.FileSize),
        CreatedAt = f.CreatedAt
    };

    private FolderResponse MapFolderResponse(Folder f) => new()
    {
        Id = f.Id,
        Name = f.Name,
        ParentId = f.ParentId,
        OwnerType = (int)f.OwnerType,
        OwnerId = f.OwnerId,
        FileCount = f.Files?.Count(f => !f.IsDeleted) ?? 0,
        Children = f.Children?.Where(c => !c.IsDeleted).Select(MapFolderResponse).ToList() ?? [],
        CreatedAt = f.CreatedAt
    };

    private static string FormatFileSize(long bytes) => bytes switch
    {
        < 1024 => $"{bytes} B",
        < 1024 * 1024 => $"{bytes / 1024.0:F1} KB",
        < 1024 * 1024 * 1024 => $"{bytes / (1024.0 * 1024):F1} MB",
        _ => $"{bytes / (1024.0 * 1024 * 1024):F2} GB"
    };

    private static string GetContentType(string extension) => extension switch
    {
        ".jpg" or ".jpeg" => "image/jpeg",
        ".png" => "image/png",
        ".gif" => "image/gif",
        ".bmp" => "image/bmp",
        ".webp" => "image/webp",
        ".svg" => "image/svg+xml",
        ".pdf" => "application/pdf",
        ".doc" => "application/msword",
        ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
        ".xls" => "application/vnd.ms-excel",
        ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        ".txt" => "text/plain",
        ".zip" => "application/zip",
        _ => "application/octet-stream"
    };
}
