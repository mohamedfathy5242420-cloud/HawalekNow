using FluentValidation;
using HawalekNow.Application.Modules.Merchants.Validation;

namespace HawalekNow.Application.Modules.Merchants.Features.Stores.ChangeStoreLogo;

public sealed class ChangeStoreLogoValidator : AbstractValidator<ChangeStoreLogoCommand>
{
    public ChangeStoreLogoValidator()
    {
        RuleFor(value => value.ActorId).NotEmpty();
        RuleFor(value => value.Id).NotEmpty();
        RuleFor(value => value.RowVersion).Must(MerchantReviewInput.Version);
        RuleFor(value => value.Content).Must(value => value is null || value.CanRead);
    }
}
