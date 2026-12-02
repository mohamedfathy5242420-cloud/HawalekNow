using FluentValidation;
using HawalekNow.Application.Modules.Merchants.Validation;

namespace HawalekNow.Application.Modules.Merchants.Features.Branches.GetPublicBranches;

public sealed class GetPublicBranchesValidator : AbstractValidator<GetPublicBranchesQuery>
{
    public GetPublicBranchesValidator()
    {
        RuleFor(value => value.StoreId).NotEmpty();
        RuleFor(value => value).Must(value => MerchantReviewInput.Page(value.Page, value.PageSize));
    }
}
