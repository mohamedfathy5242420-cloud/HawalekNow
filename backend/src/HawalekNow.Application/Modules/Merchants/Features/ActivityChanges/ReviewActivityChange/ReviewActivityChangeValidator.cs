using FluentValidation;
using HawalekNow.Application.Modules.Merchants.Validation;

namespace HawalekNow.Application.Modules.Merchants.Features.ActivityChanges.ReviewActivityChange;

public sealed class ReviewActivityChangeValidator : AbstractValidator<ReviewActivityChangeCommand>
{
    public ReviewActivityChangeValidator()
    {
        RuleFor(value => value.ActorId).NotEmpty();
        RuleFor(value => value.Id).NotEmpty();
        RuleFor(value => value).Must(value => ActivityChangeInput.Review(value.Value, value.Approve));
    }
}
