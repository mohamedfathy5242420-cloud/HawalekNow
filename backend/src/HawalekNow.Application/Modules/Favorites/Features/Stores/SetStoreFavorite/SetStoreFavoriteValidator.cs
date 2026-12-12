using FluentValidation;

namespace HawalekNow.Application.Modules.Favorites.Features.Stores.SetStoreFavorite;

public sealed class SetStoreFavoriteValidator : AbstractValidator<SetStoreFavoriteCommand>
{
    public SetStoreFavoriteValidator()
    {
        RuleFor(value => value.ActorId).NotEmpty();
        RuleFor(value => value.TargetId).NotEmpty();
    }
}
