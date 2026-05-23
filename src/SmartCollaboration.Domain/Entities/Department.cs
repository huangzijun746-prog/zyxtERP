using SmartCollaboration.Domain.Common;

namespace SmartCollaboration.Domain.Entities;

public class Department : BaseEntity
{
    public string Name { get; set; } = null!;
    public string? Code { get; set; }
    public long? ParentId { get; set; }
    public long CompanyId { get; set; }
    public long? ManagerId { get; set; }
    public int Sort { get; set; } = 0;
    public int Level { get; set; } = 0;
    public string? Path { get; set; }
    public string? Description { get; set; }

    public Company Company { get; set; } = null!;
    public Department? Parent { get; set; }
    public Employee? Manager { get; set; }
    public ICollection<Department> Children { get; set; } = new List<Department>();
    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
