using FluentValidation;
using HawalekNow.Domain.Modules.Identity;

namespace HawalekNow.Application.Modules.Identity.Features.Registration.RegisterMerchant;

public sealed class RegisterMerchantValidator : AbstractValidator<RegisterMerchantCommand>
{
    public RegisterMerchantValidator()
    {
        RuleFor(value => value.Username).Must(UsernameRules.IsValid);
        RuleFor(value => value.Email).Must(EmailRules.IsValid);
        RuleFor(value => value.Password).Must(PasswordRules.IsAcceptable);
        RuleFor(value => value.AcceptTerms).Equal(true);
    }
}
