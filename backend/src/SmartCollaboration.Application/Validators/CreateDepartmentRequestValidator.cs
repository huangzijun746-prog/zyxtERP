using FluentValidation;
using SmartCollaboration.Application.Interfaces;

namespace SmartCollaboration.Application.Validators;

public class CreateDepartmentRequestValidator : AbstractValidator<CreateDepartmentRequest>
{
    public CreateDepartmentRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("部门名称不能为空")
            .MinimumLength(2).WithMessage("部门名称至少2个字符")
            .MaximumLength(100).WithMessage("部门名称不能超过100个字符");

        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("请选择所属公司");

        RuleFor(x => x.Sort)
            .GreaterThanOrEqualTo(0).WithMessage("排序值不能为负数");
    }
}

public class UpdateDepartmentRequestValidator : AbstractValidator<UpdateDepartmentRequest>
{
    public UpdateDepartmentRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("部门名称不能为空")
            .MinimumLength(2).WithMessage("部门名称至少2个字符")
            .MaximumLength(100).WithMessage("部门名称不能超过100个字符");

        RuleFor(x => x.Sort)
            .GreaterThanOrEqualTo(0).WithMessage("排序值不能为负数");
    }
}
