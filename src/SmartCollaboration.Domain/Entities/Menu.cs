using SmartCollaboration.Domain.Common;
using SmartCollaboration.Domain.Enums;

namespace SmartCollaboration.Domain.Entities;

public class Menu : BaseEntity
{
    public long? ParentId { get; set; }
    public string Name { get; set; } = null!;
    public string? Path { get; set; }
    public string? Component { get; set; }
    public string? Icon { get; set; }
    public int Sort { get; set; } = 0;
    public MenuType Type { get; set; }
    public string? Permission { get; set; }
    public bool Visible { get; set; } = true;
    public bool KeepAlive { get; set; } = false;

    public Menu? Parent { get; set; }
    public ICollection<Menu> Children { get; set; } = new List<Menu>();
    public ICollection<RoleMenu> RoleMenus { get; set; } = new List<RoleMenu>();
}
