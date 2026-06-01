using FluentValidation;
using SmartCollaboration.Application.Interfaces;

namespace SmartCollaboration.Application.Validators;

public class CreateApprovalRequestValidator : AbstractValidator<CreateApprovalRequest>
{
    public CreateApprovalRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("审批标题不能为空")
            .MaximumLength(200).WithMessage("审批标题不能超过200个字符");

        RuleFor(x => x.Type)
            .IsInEnum().WithMessage("无效的审批类型");

        RuleFor(x => x.DepartmentId)
            .GreaterThan(0).WithMessage("请选择所属部门");

        RuleFor(x => x.Steps)
            .NotEmpty().WithMessage("审批步骤不能为空")
            .ForEach(step => step.SetValidator(new ApprovalStepRequestValidator()));
    }
}

public class ApprovalStepRequestValidator : AbstractValidator<ApprovalStepRequest>
{
    public ApprovalStepRequestValidator()
    {
        RuleFor(x => x.ApproverId)
            .GreaterThan(0).WithMessage("审批人ID无效");

        RuleFor(x => x.StepOrder)
            .GreaterThanOrEqualTo(0).WithMessage("步骤序号无效");
    }
}
