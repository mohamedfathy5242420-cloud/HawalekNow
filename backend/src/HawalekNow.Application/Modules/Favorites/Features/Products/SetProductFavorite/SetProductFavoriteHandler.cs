using MediatR;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Application.Modules.Favorites.Models;
using HawalekNow.Application.Modules.Favorites.Abstractions;

namespace HawalekNow.Application.Modules.Favorites.Features.Products.SetProductFavorite;

public sealed class SetProductFavoriteHandler(IFavoriteService service) : IRequestHandler<SetProductFavoriteCommand, Result>
{
    public Task<Result> Handle(SetProductFavoriteCommand request, CancellationToken cancellationToken) =>
        service.SetProductAsync(request.ActorId, request.TargetId, request.Saved, cancellationToken);
}
