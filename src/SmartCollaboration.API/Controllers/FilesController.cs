using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCollaboration.Application.DTOs.Response;
using SmartCollaboration.Application.Interfaces;
using SmartCollaboration.Infrastructure.Services;

namespace SmartCollaboration.API.Controllers;

[ApiController]
[Route("api/v1/files")]
[Authorize]
public class FilesController : ControllerBase
{
    private readonly IFileService _service;
    private readonly IFileStorageService _storage;

    public FilesController(IFileService service, IFileStorageService storage)
    {
        _service = service;
        _storage = storage;
    }

    private long CurrentUserId => long.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    [HttpGet]
    public async Task<ApiResponse<PageResult<FileResponse>>> GetList([FromQuery] FileQueryRequest request)
        => await _service.GetListAsync(request);

    [HttpGet("{id}")]
    public async Task<ApiResponse<FileResponse>> GetById(long id)
        => await _service.GetByIdAsync(id);

    [HttpPost("upload")]
    public async Task<ApiResponse<FileResponse>> Upload(IFormFile file, [FromQuery] long? folderId)
        => await _service.UploadAsync(file, folderId, CurrentUserId);

    [HttpPost("upload/chunk")]
    public async Task<ApiResponse<FileUploadProgress>> UploadChunk(
        IFormFile chunk,
        [FromForm] string fileName,
        [FromForm] string uploadId,
        [FromForm] int chunkIndex,
        [FromForm] int totalChunks,
        [FromForm] long? folderId)
    {
        if (chunk == null || chunk.Length == 0)
            return ApiResponse<FileUploadProgress>.Fail(400, "分片数据为空");

        using var stream = chunk.OpenReadStream();
        await _storage.SaveChunkAsync(uploadId, chunkIndex, stream);

        var progress = new FileUploadProgress
        {
            UploadId = uploadId,
            ChunksUploaded = chunkIndex + 1,
            TotalChunks = totalChunks,
            IsComplete = false
        };

        if (chunkIndex + 1 >= totalChunks)
        {
            progress.IsComplete = true;
            var completeReq = new CompleteChunkUploadRequest
            {
                UploadId = uploadId,
                FileName = fileName,
                FolderId = folderId
            };

            var result = await _service.CompleteChunkUploadAsync(completeReq, CurrentUserId);
            if (result.Code == 200)
                progress.File = result.Data;
        }

        return ApiResponse<FileUploadProgress>.Ok(progress);
    }

    [HttpGet("{id}/download")]
    public async Task<IActionResult> Download(long id)
    {
        var result = await _service.DownloadAsync(id);
        if (result.Code != 200 || result.Data == null)
            return NotFound(result.Message);

        var file = await _service.GetByIdAsync(id);
        var fileName = file.Data?.FileName ?? "download";

        return File(result.Data, "application/octet-stream", fileName);
    }

    [HttpGet("{id}/preview")]
    public async Task<IActionResult> Preview(long id)
    {
        var result = await _service.PreviewAsync(id);
        if (result.Code != 200 || result.Data == null)
            return NotFound(result.Message);

        var file = await _service.GetByIdAsync(id);
        var contentType = file.Data?.ContentType ?? "application/octet-stream";

        return File(result.Data, contentType);
    }

    [HttpDelete("{id}")]
    public async Task<ApiResponse> Delete(long id)
        => await _service.DeleteAsync(id);

    [HttpGet("{id}/versions")]
    public async Task<ApiResponse<List<FileVersionResponse>>> GetVersions(long id)
        => await _service.GetVersionsAsync(id);

    [HttpGet("folders")]
    public async Task<ApiResponse<List<FolderResponse>>> GetFolders([FromQuery] FolderQueryRequest request)
        => await _service.GetFoldersAsync(request);

    [HttpPost("folders")]
    public async Task<ApiResponse<FolderResponse>> CreateFolder([FromBody] CreateFolderRequest request)
        => await _service.CreateFolderAsync(request);

    [HttpPut("folders/{id}")]
    public async Task<ApiResponse<FolderResponse>> UpdateFolder(long id, [FromBody] UpdateFolderRequest request)
        => await _service.UpdateFolderAsync(id, request);

    [HttpDelete("folders/{id}")]
    public async Task<ApiResponse> DeleteFolder(long id)
        => await _service.DeleteFolderAsync(id);
}
