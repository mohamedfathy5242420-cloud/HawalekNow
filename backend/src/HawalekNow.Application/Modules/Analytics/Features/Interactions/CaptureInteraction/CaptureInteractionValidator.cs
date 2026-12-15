using FluentValidation;
using HawalekNow.Application.Modules.Analytics.Validation;

namespace HawalekNow.Application.Modules.Analytics.Features.Interactions.CaptureInteraction;

public sealed class CaptureInteractionValidator : AbstractValidator<CaptureInteractionCommand>
{
    public CaptureInteractionValidator()
    {
        RuleFor(value => value.Actor.Id).NotEmpty();
        RuleFor(value => value.Value).Must(AnalyticsInput.Valid);
    }
}
