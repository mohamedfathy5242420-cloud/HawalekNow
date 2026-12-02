using FluentValidation;
using HawalekNow.Application.Modules.Merchants.Validation;
using HawalekNow.Domain.Modules.Merchants;

namespace HawalekNow.Application.Modules.Merchants.Features.StoreAdministration.UpdateAdminBranch;

public sealed class UpdateAdminBranchValidator : AbstractValidator<UpdateAdminBranchCommand>
{
    public UpdateAdminBranchValidator()
    {
        RuleFor(value => value.ActorId).NotEmpty();
        RuleFor(value => value.StoreId).NotEmpty();
        RuleFor(value => value.Id).NotEmpty();
        RuleFor(value => value.Value).Must(value => value is not null
            && MerchantReviewInput.Version(value.RowVersion)
            && Store.AdminReason(value.Reason)
            && BranchInput.Details(value.Details));
    }
}
