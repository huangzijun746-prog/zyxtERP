namespace SmartCollaboration.Application.Interfaces;

public class ApprovalQueryRequest
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 15;
    public string? Keyword { get; set; }
    public int? Status { get; set; }
    public int? Type { get; set; }
    public long? ApplicantId { get; set; }
    public long? DepartmentId { get; set; }
    public bool? Pending { get; set; }
}

public class CreateApprovalRequest
{
    public string Title { get; set; } = null!;
    public int Type { get; set; }
    public string? Content { get; set; }
    public long DepartmentId { get; set; }
    public string? Remark { get; set; }
    public string? Attachments { get; set; }
    public List<ApprovalStepRequest> Steps { get; set; } = [];
}

public class ApprovalStepRequest
{
    public int StepOrder { get; set; }
    public long ApproverId { get; set; }
}

public class ApproveRequest
{
    public string? Comment { get; set; }
}

public class RejectRequest
{
    public string? Comment { get; set; }
}

public class TransferRequest
{
    public long TransferToId { get; set; }
    public string? Comment { get; set; }
}
