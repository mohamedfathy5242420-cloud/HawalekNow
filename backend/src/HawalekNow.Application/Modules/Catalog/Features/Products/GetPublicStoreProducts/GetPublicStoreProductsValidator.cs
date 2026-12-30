using FluentValidation;

namespace HawalekNow.Application.Modules.Catalog.Features.Products.GetPublicStoreProducts;

public sealed class GetPublicStoreProductsValidator : AbstractValidator<GetPublicStoreProductsQuery>
{
    public GetPublicStoreProductsValidator()
    {
        RuleFor(value => value.StoreId).NotEmpty();
        RuleFor(value => value.Page).InclusiveBetween(1, 100000);
        RuleFor(value => value.PageSize).InclusiveBetween(1, 50);
    }
}
