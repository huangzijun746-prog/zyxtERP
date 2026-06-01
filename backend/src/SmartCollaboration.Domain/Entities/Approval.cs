using SmartCollaboration.Domain.Common;
using SmartCollaboration.Domain.Enums;

namespace SmartCollaboration.Domain.Entities;

public class Approval : BaseEntity
{
    public string Title { get; set; } = null!;
    public ApprovalType Type { get; set; }
    public string? Content { get; set; }
    public long ApplicantId { get; set; }
    public long DepartmentId { get; set; }
    public ApprovalStatus Status { get; set; } = ApprovalStatus.Pending;
    public int CurrentStep { get; set; } = 1;
    public int TotalSteps { get; set; }
    public DateTime SubmittedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? Remark { get; set; }
    public string? Attachments { get; set; }

    public Employee Applicant { get; set; } = null!;
    public Department Department { get; set; } = null!;
    public ICollection<ApprovalStep> Steps { get; set; } = new List<ApprovalStep>();
    public ICollection<ApprovalRecord> Records { get; set; } = new List<ApprovalRecord>();
}
