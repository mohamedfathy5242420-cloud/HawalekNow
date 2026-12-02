using FluentValidation;
using HawalekNow.Application.Modules.Merchants.Validation;

namespace HawalekNow.Application.Modules.Merchants.Features.StoreAdministration.ListAdminStores;

public sealed class ListAdminStoresValidator : AbstractValidator<ListAdminStoresQuery>
{
    public ListAdminStoresValidator()
    {
        RuleFor(value => value.ActorId).NotEmpty();
        RuleFor(value => value).Must(value => MerchantReviewInput.Page(value.Page, value.PageSize));
    }
}
