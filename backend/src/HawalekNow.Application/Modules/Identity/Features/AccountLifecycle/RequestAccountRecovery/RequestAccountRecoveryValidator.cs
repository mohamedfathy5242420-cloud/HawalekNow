using FluentValidation;
using HawalekNow.Application.Modules.Identity.Validation;
using HawalekNow.Domain.Modules.Identity;

namespace HawalekNow.Application.Modules.Identity.Features.AccountLifecycle.RequestAccountRecovery;

public sealed class RequestAccountRecoveryValidator : AbstractValidator<RequestAccountRecoveryCommand>
{
    public RequestAccountRecoveryValidator()
    {
        RuleFor(value => value.AccountType).Must(AccountTypeInput.IsValid);
        RuleFor(value => value.Email).Must(EmailRules.IsValid);
    }
}
