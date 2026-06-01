using SmartCollaboration.Domain.Enums;

namespace SmartCollaboration.Domain.Entities;

public class ApprovalStep
{
    public long Id { get; set; }
    public long ApprovalId { get; set; }
    public int StepOrder { get; set; }
    public long ApproverId { get; set; }
    public ApprovalStepStatus Status { get; set; } = ApprovalStepStatus.Pending;
    public string? Comment { get; set; }
    public DateTime? OperatedAt { get; set; }
    public long? TransferToId { get; set; }

    public Approval Approval { get; set; } = null!;
    public User Approver { get; set; } = null!;
    public User? TransferTo { get; set; }
}
