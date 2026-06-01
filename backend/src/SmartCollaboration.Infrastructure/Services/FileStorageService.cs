using Microsoft.Extensions.Configuration;
using System.Security;

namespace SmartCollaboration.Infrastructure.Services;

public interface IFileStorageService
{
    Task<string> SaveAsync(string fileName, Stream stream);
    string GetFullPath(string relativePath);
    Task<byte[]> ReadAsync(string relativePath);
    Task DeleteAsync(string relativePath);
    Task<string> SaveChunkAsync(string uploadId, int chunkIndex, Stream stream);
    Task<string> MergeChunksAsync(string uploadId, string fileName, int totalChunks);
    void CleanupChunks(string uploadId);
}

public class FileStorageService : IFileStorageService
{
    private readonly string _basePath;
    private readonly string _tempPath;

    public FileStorageService(IConfiguration configuration)
    {
        _basePath = configuration["FileStorage:BasePath"] ?? "uploads";
        _tempPath = Path.Combine(_basePath, "temp");
        Directory.CreateDirectory(_basePath);
        Directory.CreateDirectory(_tempPath);
    }

    public async Task<string> SaveAsync(string fileName, Stream stream)
    {
        var subDir = DateTime.UtcNow.ToString("yyyyMM");
        var dir = Path.Combine(_basePath, subDir);
        Directory.CreateDirectory(dir);

        var storedName = $"{Guid.NewGuid():N}{Path.GetExtension(fileName)}";
        var filePath = Path.Combine(dir, storedName);

        using var fs = new FileStream(filePath, FileMode.Create);
        await stream.CopyToAsync(fs);

        return Path.Combine(subDir, storedName).Replace("\\", "/");
    }

    public string GetFullPath(string relativePath)
    {
        var fullPath = Path.GetFullPath(Path.Combine(_basePath, relativePath));
        if (!fullPath.StartsWith(Path.GetFullPath(_basePath)))
        {
            throw new SecurityException("非法路径访问");
        }
        return fullPath;
    }

    public async Task<byte[]> ReadAsync(string relativePath)
    {
        var fullPath = GetFullPath(relativePath);
        if (!System.IO.File.Exists(fullPath))
            throw new FileNotFoundException("文件不存在", fullPath);
        return await System.IO.File.ReadAllBytesAsync(fullPath);
    }

    public Task DeleteAsync(string relativePath)
    {
        var fullPath = GetFullPath(relativePath);
        if (System.IO.File.Exists(fullPath))
            System.IO.File.Delete(fullPath);
        return Task.CompletedTask;
    }

    public async Task<string> SaveChunkAsync(string uploadId, int chunkIndex, Stream stream)
    {
        var chunkDir = Path.Combine(_tempPath, uploadId);
        Directory.CreateDirectory(chunkDir);

        var chunkPath = Path.Combine(chunkDir, $"chunk_{chunkIndex:D6}");
        using var fs = new FileStream(chunkPath, FileMode.Create);
        await stream.CopyToAsync(fs);

        return chunkPath;
    }

    public async Task<string> MergeChunksAsync(string uploadId, string fileName, int totalChunks)
    {
        var chunkDir = Path.Combine(_tempPath, uploadId);
        var extension = Path.GetExtension(fileName);
        var storedName = $"{Guid.NewGuid():N}{extension}";
        var subDir = DateTime.UtcNow.ToString("yyyyMM");
        var dir = Path.Combine(_basePath, subDir);
        Directory.CreateDirectory(dir);

        var finalPath = Path.Combine(dir, storedName);

        using var output = new FileStream(finalPath, FileMode.Create);
        for (int i = 0; i < totalChunks; i++)
        {
            var chunkPath = Path.Combine(chunkDir, $"chunk_{i:D6}");
            if (!System.IO.File.Exists(chunkPath))
                throw new FileNotFoundException($"分片 {i} 不存在");

            var chunkBytes = await System.IO.File.ReadAllBytesAsync(chunkPath);
            await output.WriteAsync(chunkBytes);
        }

        // Cleanup chunks
        CleanupChunks(uploadId);

        return Path.Combine(subDir, storedName).Replace("\\", "/");
    }

    public void CleanupChunks(string uploadId)
    {
        var chunkDir = Path.Combine(_tempPath, uploadId);
        if (Directory.Exists(chunkDir))
            Directory.Delete(chunkDir, true);
    }
}
