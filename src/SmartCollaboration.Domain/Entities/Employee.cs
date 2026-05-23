using SmartCollaboration.Domain.Common;
using SmartCollaboration.Domain.Enums;

namespace SmartCollaboration.Domain.Entities;

public class Employee : BaseEntity
{
    public string EmployeeNo { get; set; } = null!;
    public string Name { get; set; } = null!;
    public Gender Gender { get; set; }
    public DateOnly? Birthday { get; set; }
    public string? IdCard { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Avatar { get; set; }
    public long DepartmentId { get; set; }
    public string? Position { get; set; }
    public DateOnly EntryDate { get; set; }
    public DateOnly? LeaveDate { get; set; }
    public EmployeeStatus Status { get; set; } = EmployeeStatus.Active;
    public int? WorkYears { get; set; }
    public string? Education { get; set; }
    public string? EmergencyContact { get; set; }
    public string? EmergencyPhone { get; set; }

    public Department Department { get; set; } = null!;
    public User? User { get; set; }
}
