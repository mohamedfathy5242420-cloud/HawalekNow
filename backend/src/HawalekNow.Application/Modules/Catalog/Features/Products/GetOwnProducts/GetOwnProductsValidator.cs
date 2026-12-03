using FluentValidation;

namespace HawalekNow.Application.Modules.Catalog.Features.Products.GetOwnProducts;

public sealed class GetOwnProductsValidator : AbstractValidator<GetOwnProductsQuery>
{
    public GetOwnProductsValidator()
    {
        RuleFor(value => value.ActorId).NotEmpty();
        RuleFor(value => value.StoreId).NotEmpty();
        RuleFor(value => value.Page).InclusiveBetween(1, 100000);
        RuleFor(value => value.PageSize).InclusiveBetween(1, 50);
    }
}
