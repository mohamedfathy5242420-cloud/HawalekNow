using FluentValidation;
using HawalekNow.Application.Modules.Merchants.Validation;

namespace HawalekNow.Application.Modules.Merchants.Features.ActivityChanges.RequestActivityChange;

public sealed class RequestActivityChangeValidator : AbstractValidator<RequestActivityChangeCommand>
{
    public RequestActivityChangeValidator()
    {
        RuleFor(value => value.ActorId).NotEmpty();
        RuleFor(value => value.StoreId).NotEmpty();
        RuleFor(value => value.Value).Must(ActivityChangeInput.Write);
    }
}
