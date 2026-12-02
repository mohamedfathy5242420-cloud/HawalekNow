using FluentValidation;
using HawalekNow.Application.Modules.Identity.Validation;
using HawalekNow.Domain.Modules.Identity;

namespace HawalekNow.Application.Modules.Identity.Features.Sessions.Login;

public sealed class LoginValidator : AbstractValidator<LoginCommand>
{
    public LoginValidator()
    {
        RuleFor(value => value.AccountType).Must(AccountTypeInput.IsValid);
        RuleFor(value => value.Identifier).Must((
            command,
            identifier) => EmailRules.IsValid(identifier) || (string.Equals(
                command.AccountType,
                "Merchant",
                StringComparison.OrdinalIgnoreCase)
            && UsernameRules.IsValid(identifier)));
        RuleFor(value => value.Password).NotEmpty().MaximumLength(512);
    }
}
