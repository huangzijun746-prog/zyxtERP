using SmartCollaboration.Domain.Common;

namespace SmartCollaboration.Domain.Entities;

public class Company : BaseEntity
{
    public string Name { get; set; } = null!;
    public string? ShortName { get; set; }
    public string? Logo { get; set; }
    public string? Address { get; set; }
    public string? ContactPhone { get; set; }
    public string? ContactEmail { get; set; }
    public string? Description { get; set; }

    public ICollection<Department> Departments { get; set; } = new List<Department>();
}
