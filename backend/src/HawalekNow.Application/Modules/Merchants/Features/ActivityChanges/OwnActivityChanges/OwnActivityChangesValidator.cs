using FluentValidation;
using HawalekNow.Application.Modules.Merchants.Validation;

namespace HawalekNow.Application.Modules.Merchants.Features.ActivityChanges.OwnActivityChanges;

public sealed class OwnActivityChangesValidator : AbstractValidator<OwnActivityChangesQuery>
{
    public OwnActivityChangesValidator()
    {
        RuleFor(value => value.ActorId).NotEmpty();
        RuleFor(value => value.StoreId).NotEmpty();
        RuleFor(value => value).Must(value => MerchantReviewInput.Page(value.Page, value.PageSize));
    }
}
