namespace SmartCollaboration.Domain.Entities;

public class FileVersion
{
    public long Id { get; set; }
    public long FileId { get; set; }
    public int VersionNumber { get; set; }
    public string FilePath { get; set; } = null!;
    public long FileSize { get; set; }
    public long UploaderId { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public FileEntity File { get; set; } = null!;
    public User Uploader { get; set; } = null!;
}
