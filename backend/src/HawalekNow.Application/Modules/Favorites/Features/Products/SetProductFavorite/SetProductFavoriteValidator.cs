using FluentValidation;

namespace HawalekNow.Application.Modules.Favorites.Features.Products.SetProductFavorite;

public sealed class SetProductFavoriteValidator : AbstractValidator<SetProductFavoriteCommand>
{
    public SetProductFavoriteValidator()
    {
        RuleFor(value => value.ActorId).NotEmpty();
        RuleFor(value => value.TargetId).NotEmpty();
    }
}
