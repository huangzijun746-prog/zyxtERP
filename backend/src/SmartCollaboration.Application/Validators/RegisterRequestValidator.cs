using FluentValidation;
using SmartCollaboration.Application.DTOs.Request;

namespace SmartCollaboration.Application.Validators;

public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(x => x.Username).NotEmpty().WithMessage("用户名不能为空")
            .MinimumLength(3).MaximumLength(20).WithMessage("用户名长度3-20个字符")
            .Matches(@"^[a-zA-Z0-9_一-龥]+$").WithMessage("用户名只能包含中文、字母、数字和下划线");
        RuleFor(x => x.Phone).NotEmpty().WithMessage("手机号不能为空")
            .Matches(@"^1[3-9]\d{9}$").WithMessage("请输入正确的手机号码");
        RuleFor(x => x.Password).NotEmpty().WithMessage("密码不能为空")
            .MinimumLength(6).MaximumLength(20).WithMessage("密码长度6-20位");
        RuleFor(x => x.ConfirmPassword).Equal(x => x.Password).WithMessage("两次密码不一致");
    }
}
