using FluentValidation;

namespace HawalekNow.Application.Modules.Favorites.Features.Stores.GetStoreFavorites;

public sealed class GetStoreFavoritesValidator : AbstractValidator<GetStoreFavoritesQuery>
{
    public GetStoreFavoritesValidator()
    {
        RuleFor(value => value.ActorId).NotEmpty();
        RuleFor(value => value.Page).InclusiveBetween(1, 100000);
        RuleFor(value => value.PageSize).InclusiveBetween(1, 50);
    }
}
