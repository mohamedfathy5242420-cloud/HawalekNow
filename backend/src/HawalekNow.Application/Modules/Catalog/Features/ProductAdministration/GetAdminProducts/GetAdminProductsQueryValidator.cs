using FluentValidation;
using HawalekNow.Application.Modules.Catalog.Validation;

namespace HawalekNow.Application.Modules.Catalog.Features.ProductAdministration.GetAdminProducts;

public sealed class GetAdminProductsQueryValidator : AbstractValidator<GetAdminProductsQuery>
{
    public GetAdminProductsQueryValidator() => RuleFor(value => value).Must(value => value.ActorId != Guid.Empty
        && value.StoreId != Guid.Empty
        && AdminProductInput.Page(
                value.Page,
                value.PageSize));
}
