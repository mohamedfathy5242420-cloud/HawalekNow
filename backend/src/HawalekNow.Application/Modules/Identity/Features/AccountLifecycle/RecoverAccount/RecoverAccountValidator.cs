using FluentValidation;
using HawalekNow.Application.Modules.Identity.Validation;
using HawalekNow.Domain.Modules.Identity;

namespace HawalekNow.Application.Modules.Identity.Features.AccountLifecycle.RecoverAccount;

public sealed class RecoverAccountValidator : AbstractValidator<RecoverAccountCommand>
{
    public RecoverAccountValidator()
    {
        RuleFor(value => value.AccountType).Must(AccountTypeInput.IsValid);
        RuleFor(value => value.Email).Must(EmailRules.IsValid);
        RuleFor(value => value.Code).NotNull().Matches("^[0-9]{6}$");
    }
}
