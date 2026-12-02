using FluentValidation;
using HawalekNow.Application.Modules.Identity.Validation;
using HawalekNow.Domain.Modules.Identity;

namespace HawalekNow.Application.Modules.Identity.Features.EmailConfirmation.RequestEmailCode;

public sealed class RequestEmailCodeValidator : AbstractValidator<RequestEmailCodeCommand>
{
    public RequestEmailCodeValidator()
    {
        RuleFor(value => value.AccountType).Must(AccountTypeInput.IsValid);
        RuleFor(value => value.Email).Must(EmailRules.IsValid);
    }
}
