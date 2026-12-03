using FluentValidation;
using HawalekNow.Application.Modules.Merchants.Validation;
using HawalekNow.Domain.Modules.Merchants;

namespace HawalekNow.Application.Modules.Merchants.Features.StoreAdministration.ChangeAdminStoreLogo;

public sealed class ChangeAdminStoreLogoValidator : AbstractValidator<ChangeAdminStoreLogoCommand>
{
    public ChangeAdminStoreLogoValidator()
    {
        RuleFor(value => value.ActorId).NotEmpty();
        RuleFor(value => value.Id).NotEmpty();
        RuleFor(value => value.RowVersion).Must(MerchantReviewInput.Version);
        RuleFor(value => value.Content).Must(value => value is null || value.CanRead);
        RuleFor(value => value.Reason).Must(Store.AdminReason);
    }
}
