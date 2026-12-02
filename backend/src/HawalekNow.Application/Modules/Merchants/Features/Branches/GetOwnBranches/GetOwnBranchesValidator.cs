using FluentValidation;
using HawalekNow.Application.Modules.Merchants.Validation;

namespace HawalekNow.Application.Modules.Merchants.Features.Branches.GetOwnBranches;

public sealed class GetOwnBranchesValidator : AbstractValidator<GetOwnBranchesQuery>
{
    public GetOwnBranchesValidator()
    {
        RuleFor(value => value.ActorId).NotEmpty();
        RuleFor(value => value.StoreId).NotEmpty();
        RuleFor(value => value).Must(value => MerchantReviewInput.Page(value.Page, value.PageSize));
    }
}
