namespace SmartCollaboration.Domain.Entities;

public class RoleMenu
{
    public long Id { get; set; }
    public long RoleId { get; set; }
    public long MenuId { get; set; }

    public Role Role { get; set; } = null!;
    public Menu Menu { get; set; } = null!;
}
