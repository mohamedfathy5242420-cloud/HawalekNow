using FluentValidation;
using HawalekNow.Application.Modules.Merchants.Validation;

namespace HawalekNow.Application.Modules.Merchants.Features.ActivityChanges.AdminActivityChanges;

public sealed class AdminActivityChangesValidator : AbstractValidator<AdminActivityChangesQuery>
{
    public AdminActivityChangesValidator()
    {
        RuleFor(value => value.ActorId).NotEmpty();
        RuleFor(value => value).Must(value => ActivityChangeInput.Status(value.Status)
            && MerchantReviewInput.Page(
                value.Page,
                value.PageSize));
    }
}
