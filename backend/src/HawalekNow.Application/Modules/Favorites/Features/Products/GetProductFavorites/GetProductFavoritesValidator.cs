using FluentValidation;

namespace HawalekNow.Application.Modules.Favorites.Features.Products.GetProductFavorites;

public sealed class GetProductFavoritesValidator : AbstractValidator<GetProductFavoritesQuery>
{
    public GetProductFavoritesValidator()
    {
        RuleFor(value => value.ActorId).NotEmpty();
        RuleFor(value => value.Page).InclusiveBetween(1, 100000);
        RuleFor(value => value.PageSize).InclusiveBetween(1, 50);
    }
}
