using Microsoft.EntityFrameworkCore;
using SmartCollaboration.Application.DTOs.Response;
using SmartCollaboration.Application.Interfaces;
using SmartCollaboration.Domain.Entities;
using SmartCollaboration.Domain.Enums;
using SmartCollaboration.Infrastructure.Data;

namespace SmartCollaboration.Application.Services;

public class ApprovalService : IApprovalService
{
    private readonly AppDbContext _db;

    public ApprovalService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ApiResponse<PageResult<ApprovalResponse>>> GetListAsync(ApprovalQueryRequest request)
    {
        if (request.Page < 1) request.Page = 1;
        if (request.PageSize < 1 || request.PageSize > 100) request.PageSize = 20;

        var query = _db.Approvals
            .Include(a => a.Applicant)
            .Include(a => a.Department)
            .Include(a => a.Steps).ThenInclude(s => s.Approver)
            .Include(a => a.Steps).ThenInclude(s => s.TransferTo)
            .Include(a => a.Records).ThenInclude(r => r.Operator)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Keyword))
        {
            var kw = request.Keyword.Trim();
            query = query.Where(a => a.Title.Contains(kw));
        }

        if (request.Status.HasValue)
            query = query.Where(a => (int)a.Status == request.Status.Value);

        if (request.Type.HasValue)
            query = query.Where(a => (int)a.Type == request.Type.Value);

        if (request.ApplicantId.HasValue)
            query = query.Where(a => a.ApplicantId == request.ApplicantId.Value);

        if (request.DepartmentId.HasValue)
            query = query.Where(a => a.DepartmentId == request.DepartmentId.Value);

        if (request.Pending == true)
            query = query.Where(a => a.Status == ApprovalStatus.Pending);

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(a => a.CreatedAt)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync();

        return ApiResponse<PageResult<ApprovalResponse>>.Ok(new PageResult<ApprovalResponse>
        {
            Items = items.Select(MapToResponse).ToList(),
            Total = total,
            Page = request.Page,
            PageSize = request.PageSize
        });
    }

    public async Task<ApiResponse<ApprovalResponse>> GetByIdAsync(long id)
    {
        var approval = await _db.Approvals
            .Include(a => a.Applicant)
            .Include(a => a.Department)
            .Include(a => a.Steps).ThenInclude(s => s.Approver)
            .Include(a => a.Steps).ThenInclude(s => s.TransferTo)
            .Include(a => a.Records).ThenInclude(r => r.Operator)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (approval == null)
            return ApiResponse<ApprovalResponse>.Fail(404, "审批单不存在");

        return ApiResponse<ApprovalResponse>.Ok(MapToResponse(approval));
    }

    public async Task<ApiResponse<ApprovalResponse>> CreateAsync(CreateApprovalRequest request, long applicantId)
    {
        if (request.Steps == null || request.Steps.Count == 0)
            return ApiResponse<ApprovalResponse>.Fail(400, "审批链至少需要一个审批步骤");

        var approval = new Approval
        {
            Title = request.Title,
            Type = (ApprovalType)request.Type,
            Content = request.Content,
            ApplicantId = applicantId,
            DepartmentId = request.DepartmentId,
            Status = ApprovalStatus.Pending,
            CurrentStep = 1,
            TotalSteps = request.Steps.Count,
            SubmittedAt = DateTime.UtcNow,
            Remark = request.Remark,
            Attachments = request.Attachments,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _db.Approvals.Add(approval);
        await _db.SaveChangesAsync();

        foreach (var stepReq in request.Steps)
        {
            _db.ApprovalSteps.Add(new ApprovalStep
            {
                ApprovalId = approval.Id,
                StepOrder = stepReq.StepOrder,
                ApproverId = stepReq.ApproverId,
                Status = ApprovalStepStatus.Pending
            });
        }

        _db.ApprovalRecords.Add(new ApprovalRecord
        {
            ApprovalId = approval.Id,
            StepOrder = 0,
            OperatorId = applicantId,
            Action = ApprovalRecordAction.Submit,
            OperatedAt = DateTime.UtcNow
        });

        await _db.SaveChangesAsync();

        approval = await _db.Approvals
            .Include(a => a.Applicant)
            .Include(a => a.Department)
            .Include(a => a.Steps).ThenInclude(s => s.Approver)
            .Include(a => a.Steps).ThenInclude(s => s.TransferTo)
            .Include(a => a.Records).ThenInclude(r => r.Operator)
            .FirstAsync(a => a.Id == approval.Id);

        return ApiResponse<ApprovalResponse>.Ok(MapToResponse(approval), "审批提交成功");
    }

    public async Task<ApiResponse<ApprovalResponse>> ApproveAsync(long id, ApproveRequest request, long operatorId)
    {
        var approval = await _db.Approvals
            .Include(a => a.Steps)
            .Include(a => a.Records)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (approval == null)
            return ApiResponse<ApprovalResponse>.Fail(404, "审批单不存在");

        if (approval.Status != ApprovalStatus.Pending)
            return ApiResponse<ApprovalResponse>.Fail(400, "该审批单已处理完毕");

        var currentStepEntity = approval.Steps
            .FirstOrDefault(s => s.StepOrder == approval.CurrentStep && s.Status == ApprovalStepStatus.Pending);

        if (currentStepEntity == null)
            return ApiResponse<ApprovalResponse>.Fail(400, "当前审批步骤异常");

        if (currentStepEntity.ApproverId != operatorId)
            return ApiResponse<ApprovalResponse>.Fail(403, "您不是当前步骤的审批人");

        currentStepEntity.Status = ApprovalStepStatus.Approved;
        currentStepEntity.Comment = request.Comment;
        currentStepEntity.OperatedAt = DateTime.UtcNow;

        _db.ApprovalRecords.Add(new ApprovalRecord
        {
            ApprovalId = approval.Id,
            StepOrder = approval.CurrentStep,
            OperatorId = operatorId,
            Action = ApprovalRecordAction.Approve,
            Comment = request.Comment,
            OperatedAt = DateTime.UtcNow
        });

        if (approval.CurrentStep >= approval.TotalSteps)
        {
            approval.Status = ApprovalStatus.Approved;
            approval.CompletedAt = DateTime.UtcNow;
        }
        else
        {
            approval.CurrentStep++;
        }

        approval.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        approval = await _db.Approvals
            .Include(a => a.Applicant)
            .Include(a => a.Department)
            .Include(a => a.Steps).ThenInclude(s => s.Approver)
            .Include(a => a.Steps).ThenInclude(s => s.TransferTo)
            .Include(a => a.Records).ThenInclude(r => r.Operator)
            .FirstAsync(a => a.Id == approval.Id);

        return ApiResponse<ApprovalResponse>.Ok(MapToResponse(approval), "审批已通过");
    }

    public async Task<ApiResponse<ApprovalResponse>> RejectAsync(long id, RejectRequest request, long operatorId)
    {
        var approval = await _db.Approvals
            .Include(a => a.Steps)
            .Include(a => a.Records)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (approval == null)
            return ApiResponse<ApprovalResponse>.Fail(404, "审批单不存在");

        if (approval.Status != ApprovalStatus.Pending)
            return ApiResponse<ApprovalResponse>.Fail(400, "该审批单已处理完毕");

        var currentStepEntity = approval.Steps
            .FirstOrDefault(s => s.StepOrder == approval.CurrentStep && s.Status == ApprovalStepStatus.Pending);

        if (currentStepEntity == null)
            return ApiResponse<ApprovalResponse>.Fail(400, "当前审批步骤异常");

        if (currentStepEntity.ApproverId != operatorId)
            return ApiResponse<ApprovalResponse>.Fail(403, "您不是当前步骤的审批人");

        currentStepEntity.Status = ApprovalStepStatus.Rejected;
        currentStepEntity.Comment = request.Comment;
        currentStepEntity.OperatedAt = DateTime.UtcNow;

        _db.ApprovalRecords.Add(new ApprovalRecord
        {
            ApprovalId = approval.Id,
            StepOrder = approval.CurrentStep,
            OperatorId = operatorId,
            Action = ApprovalRecordAction.Reject,
            Comment = request.Comment,
            OperatedAt = DateTime.UtcNow
        });

        approval.Status = ApprovalStatus.Rejected;
        approval.CompletedAt = DateTime.UtcNow;
        approval.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        approval = await _db.Approvals
            .Include(a => a.Applicant)
            .Include(a => a.Department)
            .Include(a => a.Steps).ThenInclude(s => s.Approver)
            .Include(a => a.Steps).ThenInclude(s => s.TransferTo)
            .Include(a => a.Records).ThenInclude(r => r.Operator)
            .FirstAsync(a => a.Id == approval.Id);

        return ApiResponse<ApprovalResponse>.Ok(MapToResponse(approval), "审批已驳回");
    }

    public async Task<ApiResponse<ApprovalResponse>> TransferAsync(long id, TransferRequest request, long operatorId)
    {
        var approval = await _db.Approvals
            .Include(a => a.Steps)
            .Include(a => a.Records)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (approval == null)
            return ApiResponse<ApprovalResponse>.Fail(404, "审批单不存在");

        if (approval.Status != ApprovalStatus.Pending)
            return ApiResponse<ApprovalResponse>.Fail(400, "该审批单已处理完毕");

        var currentStepEntity = approval.Steps
            .FirstOrDefault(s => s.StepOrder == approval.CurrentStep && s.Status == ApprovalStepStatus.Pending);

        if (currentStepEntity == null)
            return ApiResponse<ApprovalResponse>.Fail(400, "当前审批步骤异常");

        if (currentStepEntity.ApproverId != operatorId)
            return ApiResponse<ApprovalResponse>.Fail(403, "您不是当前步骤的审批人");

        if (!await _db.Users.AnyAsync(u => u.Id == request.TransferToId))
            return ApiResponse<ApprovalResponse>.Fail(400, "转交目标用户不存在");

        var oldApproverId = currentStepEntity.ApproverId;
        currentStepEntity.ApproverId = request.TransferToId;
        currentStepEntity.TransferToId = request.TransferToId;

        _db.ApprovalRecords.Add(new ApprovalRecord
        {
            ApprovalId = approval.Id,
            StepOrder = approval.CurrentStep,
            OperatorId = operatorId,
            Action = ApprovalRecordAction.Transfer,
            Comment = request.Comment,
            OperatedAt = DateTime.UtcNow
        });

        approval.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        approval = await _db.Approvals
            .Include(a => a.Applicant)
            .Include(a => a.Department)
            .Include(a => a.Steps).ThenInclude(s => s.Approver)
            .Include(a => a.Steps).ThenInclude(s => s.TransferTo)
            .Include(a => a.Records).ThenInclude(r => r.Operator)
            .FirstAsync(a => a.Id == approval.Id);

        return ApiResponse<ApprovalResponse>.Ok(MapToResponse(approval), "审批已转交");
    }

    private static ApprovalResponse MapToResponse(Approval a) => new()
    {
        Id = a.Id,
        Title = a.Title,
        Type = (int)a.Type,
        Content = a.Content,
        ApplicantId = a.ApplicantId,
        ApplicantName = a.Applicant?.Name,
        ApplicantAvatar = a.Applicant?.Avatar,
        DepartmentId = a.DepartmentId,
        DepartmentName = a.Department?.Name,
        Status = (int)a.Status,
        CurrentStep = a.CurrentStep,
        TotalSteps = a.TotalSteps,
        SubmittedAt = a.SubmittedAt,
        CompletedAt = a.CompletedAt,
        Remark = a.Remark,
        Attachments = a.Attachments,
        Steps = a.Steps.Select(s => new ApprovalStepResponse
        {
            Id = s.Id,
            ApprovalId = s.ApprovalId,
            StepOrder = s.StepOrder,
            ApproverId = s.ApproverId,
            ApproverName = s.Approver?.Username,
            ApproverAvatar = s.Approver?.Avatar,
            Status = (int)s.Status,
            Comment = s.Comment,
            OperatedAt = s.OperatedAt,
            TransferToId = s.TransferToId,
            TransferToName = s.TransferTo?.Username
        }).ToList(),
        Records = a.Records.Select(r => new ApprovalRecordResponse
        {
            Id = r.Id,
            ApprovalId = r.ApprovalId,
            StepOrder = r.StepOrder,
            OperatorId = r.OperatorId,
            OperatorName = r.Operator?.Username,
            OperatorAvatar = r.Operator?.Avatar,
            Action = (int)r.Action,
            Comment = r.Comment,
            OperatedAt = r.OperatedAt
        }).ToList(),
        CreatedAt = a.CreatedAt
    };
}
