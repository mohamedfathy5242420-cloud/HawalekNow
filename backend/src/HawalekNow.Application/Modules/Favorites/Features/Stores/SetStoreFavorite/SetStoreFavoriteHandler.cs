using MediatR;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Application.Modules.Favorites.Models;
using HawalekNow.Application.Modules.Favorites.Abstractions;

namespace HawalekNow.Application.Modules.Favorites.Features.Stores.SetStoreFavorite;

public sealed class SetStoreFavoriteHandler(IFavoriteService service) : IRequestHandler<SetStoreFavoriteCommand, Result>
{
    public Task<Result> Handle(SetStoreFavoriteCommand request, CancellationToken cancellationToken) =>
        service.SetStoreAsync(request.ActorId, request.TargetId, request.Saved, cancellationToken);
}
