using FluentValidation;

namespace HawalekNow.Application.Modules.Identity.Features.AccountLifecycle.DeleteAccount;

public sealed class DeleteAccountValidator : AbstractValidator<DeleteAccountCommand>
{
    public DeleteAccountValidator()
    {
        RuleFor(value => value.UserId).NotEmpty();
        RuleFor(value => value.Password).NotEmpty().MaximumLength(256);
    }
}
