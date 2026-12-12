using MediatR;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Application.Modules.Favorites.Models;
using HawalekNow.Application.Modules.Favorites.Abstractions;

namespace HawalekNow.Application.Modules.Favorites.Features.Stores.GetStoreFavorites;

public sealed class GetStoreFavoritesHandler(IFavoriteService service) : IRequestHandler<GetStoreFavoritesQuery, Result<FavoritePage>>
{
    public Task<Result<FavoritePage>> Handle(GetStoreFavoritesQuery request, CancellationToken cancellationToken) =>
        service.StoresAsync(request.ActorId, request.Page, request.PageSize, cancellationToken);
}
