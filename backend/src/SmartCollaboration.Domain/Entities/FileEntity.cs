using SmartCollaboration.Domain.Common;

namespace SmartCollaboration.Domain.Entities;

public class FileEntity : BaseEntity
{
    public string FileName { get; set; } = null!;
    public string StoredName { get; set; } = null!;
    public string FilePath { get; set; } = null!;
    public long FileSize { get; set; }
    public string? ContentType { get; set; }
    public string? Extension { get; set; }
    public long? FolderId { get; set; }
    public long UploaderId { get; set; }
    public bool IsPublic { get; set; } = false;
    public int DownloadCount { get; set; } = 0;
    public string? MD5Hash { get; set; }

    public Folder? Folder { get; set; }
    public User Uploader { get; set; } = null!;
    public ICollection<FileVersion> Versions { get; set; } = new List<FileVersion>();
}
