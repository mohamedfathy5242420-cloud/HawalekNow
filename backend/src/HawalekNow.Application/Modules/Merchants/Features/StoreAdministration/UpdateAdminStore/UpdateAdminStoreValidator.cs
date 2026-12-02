using FluentValidation;
using HawalekNow.Application.Modules.Merchants.Validation;
using HawalekNow.Domain.Modules.Merchants;

namespace HawalekNow.Application.Modules.Merchants.Features.StoreAdministration.UpdateAdminStore;

public sealed class UpdateAdminStoreValidator : AbstractValidator<UpdateAdminStoreCommand>
{
    public UpdateAdminStoreValidator()
    {
        RuleFor(value => value.ActorId).NotEmpty();
        RuleFor(value => value.Id).NotEmpty();
        RuleFor(value => value.Value).Must(value => value is not null
            && MerchantReviewInput.Version(value.RowVersion)
            && Store.AdminReason(value.Reason)
            && StoreInput.Details(value.Details));
    }
}
