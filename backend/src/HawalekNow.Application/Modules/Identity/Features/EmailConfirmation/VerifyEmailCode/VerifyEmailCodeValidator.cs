using FluentValidation;
using HawalekNow.Application.Modules.Identity.Validation;
using HawalekNow.Domain.Modules.Identity;

namespace HawalekNow.Application.Modules.Identity.Features.EmailConfirmation.VerifyEmailCode;

public sealed class VerifyEmailCodeValidator : AbstractValidator<VerifyEmailCodeCommand>
{
    public VerifyEmailCodeValidator()
    {
        RuleFor(value => value.AccountType).Must(AccountTypeInput.IsValid);
        RuleFor(value => value.Email).Must(EmailRules.IsValid);
        RuleFor(value => value.Code).NotNull().Matches("^[0-9]{6}$");
    }
}
