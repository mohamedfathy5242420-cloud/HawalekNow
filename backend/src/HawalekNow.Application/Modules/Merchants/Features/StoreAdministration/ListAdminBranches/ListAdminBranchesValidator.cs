using FluentValidation;
using HawalekNow.Application.Modules.Merchants.Validation;

namespace HawalekNow.Application.Modules.Merchants.Features.StoreAdministration.ListAdminBranches;

public sealed class ListAdminBranchesValidator : AbstractValidator<ListAdminBranchesQuery>
{
    public ListAdminBranchesValidator()
    {
        RuleFor(value => value.ActorId).NotEmpty();
        RuleFor(value => value.StoreId).NotEmpty();
        RuleFor(value => value).Must(value => MerchantReviewInput.Page(value.Page, value.PageSize));
    }
}
