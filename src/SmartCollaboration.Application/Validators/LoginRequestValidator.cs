using FluentValidation;
using SmartCollaboration.Application.DTOs.Request;

namespace SmartCollaboration.Application.Validators;

public class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Username).NotEmpty().WithMessage("用户名不能为空")
            .MinimumLength(2).WithMessage("用户名至少2个字符");
        RuleFor(x => x.Password).NotEmpty().WithMessage("密码不能为空")
            .MinimumLength(6).WithMessage("密码至少6位");
    }
}
