using FluentValidation;
using HawalekNow.Application.Modules.Merchants.Validation;
using HawalekNow.Domain.Modules.Merchants;

namespace HawalekNow.Application.Modules.Merchants.Features.StoreAdministration.ModerateStore;

public sealed class ModerateStoreValidator : AbstractValidator<ModerateStoreCommand>
{
    public ModerateStoreValidator()
    {
        RuleFor(value => value.ActorId).NotEmpty();
        RuleFor(value => value.Id).NotEmpty();
        RuleFor(value => value.Action).IsInEnum();
        RuleFor(value => value.Value).Must(value => value is not null
            && MerchantReviewInput.Version(value.RowVersion)
            && Store.AdminReason(value.Reason));
    }
}
