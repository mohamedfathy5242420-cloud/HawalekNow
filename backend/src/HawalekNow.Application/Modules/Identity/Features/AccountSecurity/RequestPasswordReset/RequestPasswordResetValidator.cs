using FluentValidation;
using HawalekNow.Application.Modules.Identity.Validation;
using HawalekNow.Domain.Modules.Identity;

namespace HawalekNow.Application.Modules.Identity.Features.AccountSecurity.RequestPasswordReset;

public sealed class RequestPasswordResetValidator : AbstractValidator<RequestPasswordResetCommand>
{
    public RequestPasswordResetValidator()
    {
        RuleFor(value => value.AccountType).Must(AccountTypeInput.IsValid);
        RuleFor(value => value.Email).Must(EmailRules.IsValid);
    }
}
