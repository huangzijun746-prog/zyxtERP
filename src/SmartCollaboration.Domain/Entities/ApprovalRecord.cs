using SmartCollaboration.Domain.Enums;

namespace SmartCollaboration.Domain.Entities;

public class ApprovalRecord
{
    public long Id { get; set; }
    public long ApprovalId { get; set; }
    public int StepOrder { get; set; }
    public long OperatorId { get; set; }
    public ApprovalRecordAction Action { get; set; }
    public string? Comment { get; set; }
    public DateTime OperatedAt { get; set; }

    public Approval Approval { get; set; } = null!;
    public User Operator { get; set; } = null!;
}
