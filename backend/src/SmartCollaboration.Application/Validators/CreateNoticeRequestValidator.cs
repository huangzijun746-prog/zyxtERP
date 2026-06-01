using FluentValidation;
using SmartCollaboration.Application.Interfaces;

namespace SmartCollaboration.Application.Validators;

public class CreateNoticeRequestValidator : AbstractValidator<CreateNoticeRequest>
{
    public CreateNoticeRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().WithMessage("公告标题不能为空")
            .MaximumLength(200).WithMessage("标题不能超过200字");

        RuleFor(x => x.Content).NotEmpty().WithMessage("公告内容不能为空");

        RuleFor(x => x.Summary).MaximumLength(500).WithMessage("摘要不能超过500字");

        RuleFor(x => x.PublishScope).IsInEnum().WithMessage("发布范围无效");
    }
}
