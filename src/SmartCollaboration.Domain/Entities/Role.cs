using SmartCollaboration.Domain.Common;

namespace SmartCollaboration.Domain.Entities;

public class Role : BaseEntity
{
    public string Name { get; set; } = null!;
    public string Code { get; set; } = null!;
    public string? Description { get; set; }
    public bool IsSystem { get; set; } = false;

    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    public ICollection<RoleMenu> RoleMenus { get; set; } = new List<RoleMenu>();
}
