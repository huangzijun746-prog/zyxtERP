using FluentValidation;
using SmartCollaboration.Application.Interfaces;

namespace SmartCollaboration.Application.Validators;

public class CreateTaskRequestValidator : AbstractValidator<CreateTaskRequest>
{
    public CreateTaskRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("任务标题不能为空")
            .MaximumLength(200).WithMessage("任务标题不能超过200个字符");

        RuleFor(x => x.Description)
            .MaximumLength(2000).WithMessage("任务描述不能超过2000个字符");

        RuleFor(x => x.DueDate)
            .Must(d => d == null || d > DateOnly.FromDateTime(DateTime.UtcNow))
            .WithMessage("截止日期必须晚于当前日期");

        RuleFor(x => x.Priority)
            .IsInEnum().WithMessage("无效的优先级");
    }
}

public class UpdateTaskRequestValidator : AbstractValidator<UpdateTaskRequest>
{
    public UpdateTaskRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("任务标题不能为空")
            .MaximumLength(200).WithMessage("任务标题不能超过200个字符");

        RuleFor(x => x.Description)
            .MaximumLength(2000).WithMessage("任务描述不能超过2000个字符");

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("无效的任务状态");

        RuleFor(x => x.Priority)
            .IsInEnum().WithMessage("无效的优先级");

        RuleFor(x => x.Progress)
            .InclusiveBetween(0, 100).WithMessage("进度应在0-100之间");
    }
}
