using FluentValidation;
using HawalekNow.Application.Modules.Merchants.Validation;

namespace HawalekNow.Application.Modules.Merchants.Features.Branches.UpdateBranch;

public sealed class UpdateBranchValidator : AbstractValidator<UpdateBranchCommand>
{
    public UpdateBranchValidator()
    {
        RuleFor(value => value.ActorId).NotEmpty();
        RuleFor(value => value.StoreId).NotEmpty();
        RuleFor(value => value.Id).NotEmpty();
        RuleFor(value => value.Value).Must(value => value is not null
            && MerchantReviewInput.Version(value.RowVersion)
            && BranchInput.Details(value.Details));
    }
}
