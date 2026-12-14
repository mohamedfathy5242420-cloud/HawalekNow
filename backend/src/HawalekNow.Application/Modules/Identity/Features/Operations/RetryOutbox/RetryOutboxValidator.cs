using FluentValidation;

namespace HawalekNow.Application.Modules.Identity.Features.Operations.RetryOutbox;

public sealed class RetryOutboxValidator : AbstractValidator<RetryOutboxCommand>
{
    public RetryOutboxValidator()
    {
        RuleFor(value => value.ActorId).NotEmpty();
        RuleFor(value => value.MessageId).NotEmpty();
        RuleFor(value => value.Value).Must(value => value is not null &&
            !string.IsNullOrWhiteSpace(value.Reason) && value.Reason.Trim().Length <= 1000 && !value.Reason.Contains('\0') &&
            Convert.TryFromBase64String(value.RowVersion ?? "", new byte[8], out var written) && written == 8);
    }
}
