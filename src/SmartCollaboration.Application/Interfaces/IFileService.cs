using Microsoft.AspNetCore.Http;
using SmartCollaboration.Application.DTOs.Response;

namespace SmartCollaboration.Application.Interfaces;

public interface IFileService
{
    Task<ApiResponse<PageResult<FileResponse>>> GetListAsync(FileQueryRequest request);
    Task<ApiResponse<FileResponse>> GetByIdAsync(long id);
    Task<ApiResponse<FileResponse>> UploadAsync(IFormFile file, long? folderId, long uploaderId);
    Task<ApiResponse<FileUploadProgress>> UploadChunkAsync(UploadChunkRequest request, long uploaderId);
    Task<ApiResponse<FileResponse>> CompleteChunkUploadAsync(CompleteChunkUploadRequest request, long uploaderId);
    Task<ApiResponse<byte[]>> DownloadAsync(long id);
    Task<ApiResponse<byte[]>> PreviewAsync(long id);
    Task<ApiResponse> DeleteAsync(long id);
    Task<ApiResponse<List<FileVersionResponse>>> GetVersionsAsync(long id);
    Task<ApiResponse<FolderResponse>> CreateFolderAsync(CreateFolderRequest request);
    Task<ApiResponse<FolderResponse>> UpdateFolderAsync(long id, UpdateFolderRequest request);
    Task<ApiResponse> DeleteFolderAsync(long id);
    Task<ApiResponse<List<FolderResponse>>> GetFoldersAsync(FolderQueryRequest request);
}

public class FileQueryRequest
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string? Keyword { get; set; }
    public long? FolderId { get; set; }
    public int? OwnerType { get; set; }
    public long? OwnerId { get; set; }
}

public class UploadChunkRequest
{
    public string FileName { get; set; } = null!;
    public string UploadId { get; set; } = null!;
    public int ChunkIndex { get; set; }
    public int TotalChunks { get; set; }
    public long FileSize { get; set; }
    public string? MD5Hash { get; set; }
    public long? FolderId { get; set; }
}

public class CompleteChunkUploadRequest
{
    public string UploadId { get; set; } = null!;
    public string FileName { get; set; } = null!;
    public long? FolderId { get; set; }
}

public class CreateFolderRequest
{
    public string Name { get; set; } = null!;
    public long? ParentId { get; set; }
    public int OwnerType { get; set; }
    public long OwnerId { get; set; }
}

public class UpdateFolderRequest
{
    public string Name { get; set; } = null!;
}

public class FolderQueryRequest
{
    public long? ParentId { get; set; }
    public int? OwnerType { get; set; }
    public long? OwnerId { get; set; }
}

public class FileResponse
{
    public long Id { get; set; }
    public string FileName { get; set; } = null!;
    public string StoredName { get; set; } = null!;
    public long FileSize { get; set; }
    public string? ContentType { get; set; }
    public string? Extension { get; set; }
    public long? FolderId { get; set; }
    public string? FolderName { get; set; }
    public long UploaderId { get; set; }
    public string? UploaderName { get; set; }
    public bool IsPublic { get; set; }
    public int DownloadCount { get; set; }
    public string? MD5Hash { get; set; }
    public int VersionCount { get; set; }
    public string? FileSizeDisplay { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class FileVersionResponse
{
    public long Id { get; set; }
    public int VersionNumber { get; set; }
    public long FileSize { get; set; }
    public long UploaderId { get; set; }
    public string? UploaderName { get; set; }
    public string? Comment { get; set; }
    public string? FileSizeDisplay { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class FolderResponse
{
    public long Id { get; set; }
    public string Name { get; set; } = null!;
    public long? ParentId { get; set; }
    public int OwnerType { get; set; }
    public long OwnerId { get; set; }
    public int FileCount { get; set; }
    public List<FolderResponse> Children { get; set; } = [];
    public DateTime CreatedAt { get; set; }
}

public class FileUploadProgress
{
    public string UploadId { get; set; } = null!;
    public int ChunksUploaded { get; set; }
    public int TotalChunks { get; set; }
    public bool IsComplete { get; set; }
    public FileResponse? File { get; set; }
}
