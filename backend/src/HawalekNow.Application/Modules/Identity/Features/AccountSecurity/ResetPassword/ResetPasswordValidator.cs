using FluentValidation;
using HawalekNow.Application.Modules.Identity.Validation;
using HawalekNow.Domain.Modules.Identity;

namespace HawalekNow.Application.Modules.Identity.Features.AccountSecurity.ResetPassword;

public sealed class ResetPasswordValidator : AbstractValidator<ResetPasswordCommand>
{
    public ResetPasswordValidator()
    {
        RuleFor(value => value.AccountType).Must(AccountTypeInput.IsValid);
        RuleFor(value => value.Email).Must(EmailRules.IsValid);
        RuleFor(value => value.Code).NotNull().Matches("^[0-9]{6}$");
        RuleFor(value => value.NewPassword).Must(PasswordRules.IsAcceptable);
    }
}
