namespace SmartCollaboration.Application.DTOs.Response;

public class ApprovalResponse
{
    public long Id { get; set; }
    public string Title { get; set; } = null!;
    public int Type { get; set; }
    public string? Content { get; set; }
    public long ApplicantId { get; set; }
    public string? ApplicantName { get; set; }
    public string? ApplicantAvatar { get; set; }
    public long DepartmentId { get; set; }
    public string? DepartmentName { get; set; }
    public int Status { get; set; }
    public int CurrentStep { get; set; }
    public int TotalSteps { get; set; }
    public DateTime SubmittedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? Remark { get; set; }
    public string? Attachments { get; set; }
    public List<ApprovalStepResponse> Steps { get; set; } = [];
    public List<ApprovalRecordResponse> Records { get; set; } = [];
    public DateTime CreatedAt { get; set; }
}

public class ApprovalStepResponse
{
    public long Id { get; set; }
    public long ApprovalId { get; set; }
    public int StepOrder { get; set; }
    public long ApproverId { get; set; }
    public string? ApproverName { get; set; }
    public string? ApproverAvatar { get; set; }
    public int Status { get; set; }
    public string? Comment { get; set; }
    public DateTime? OperatedAt { get; set; }
    public long? TransferToId { get; set; }
    public string? TransferToName { get; set; }
}

public class ApprovalRecordResponse
{
    public long Id { get; set; }
    public long ApprovalId { get; set; }
    public int StepOrder { get; set; }
    public long OperatorId { get; set; }
    public string? OperatorName { get; set; }
    public string? OperatorAvatar { get; set; }
    public int Action { get; set; }
    public string? Comment { get; set; }
    public DateTime OperatedAt { get; set; }
}
