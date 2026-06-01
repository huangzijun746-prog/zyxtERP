using FluentValidation;
using SmartCollaboration.Application.Interfaces;

namespace SmartCollaboration.Application.Validators;

public class CreateEmployeeRequestValidator : AbstractValidator<CreateEmployeeRequest>
{
    public CreateEmployeeRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("员工姓名不能为空")
            .MinimumLength(2).WithMessage("姓名至少2个字符")
            .MaximumLength(50).WithMessage("姓名不能超过50个字符");

        RuleFor(x => x.DepartmentId)
            .GreaterThan(0).WithMessage("请选择所属部门");

        RuleFor(x => x.Phone)
            .Matches(@"^1[3-9]\d{9}$").When(x => !string.IsNullOrEmpty(x.Phone))
            .WithMessage("手机号格式不正确");

        RuleFor(x => x.Email)
            .EmailAddress().When(x => !string.IsNullOrEmpty(x.Email))
            .WithMessage("邮箱格式不正确");

        RuleFor(x => x.EntryDate)
            .NotEmpty().WithMessage("入职日期不能为空");

        RuleFor(x => x.Gender)
            .IsInEnum().WithMessage("无效的性别");
    }
}

public class UpdateEmployeeRequestValidator : AbstractValidator<UpdateEmployeeRequest>
{
    public UpdateEmployeeRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("员工姓名不能为空")
            .MinimumLength(2).WithMessage("姓名至少2个字符")
            .MaximumLength(50).WithMessage("姓名不能超过50个字符");

        RuleFor(x => x.DepartmentId)
            .GreaterThan(0).WithMessage("请选择所属部门");

        RuleFor(x => x.Phone)
            .Matches(@"^1[3-9]\d{9}$").When(x => !string.IsNullOrEmpty(x.Phone))
            .WithMessage("手机号格式不正确");

        RuleFor(x => x.Email)
            .EmailAddress().When(x => !string.IsNullOrEmpty(x.Email))
            .WithMessage("邮箱格式不正确");

        RuleFor(x => x.Gender)
            .IsInEnum().WithMessage("无效的性别");

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("无效的员工状态");
    }
}
