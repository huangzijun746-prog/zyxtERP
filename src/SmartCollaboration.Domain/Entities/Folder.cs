using SmartCollaboration.Domain.Common;
using SmartCollaboration.Domain.Enums;

namespace SmartCollaboration.Domain.Entities;

public class Folder : BaseEntity
{
    public string Name { get; set; } = null!;
    public long? ParentId { get; set; }
    public FolderOwnerType OwnerType { get; set; }
    public long OwnerId { get; set; }

    public Folder? Parent { get; set; }
    public ICollection<Folder> Children { get; set; } = new List<Folder>();
    public ICollection<FileEntity> Files { get; set; } = new List<FileEntity>();
}
