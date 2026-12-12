using MediatR;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Application.Modules.Favorites.Models;
using HawalekNow.Application.Modules.Favorites.Abstractions;

namespace HawalekNow.Application.Modules.Favorites.Features.Products.GetProductFavorites;

public sealed class GetProductFavoritesHandler(IFavoriteService service) : IRequestHandler<GetProductFavoritesQuery, Result<FavoritePage>>
{
    public Task<Result<FavoritePage>> Handle(GetProductFavoritesQuery request, CancellationToken cancellationToken) =>
        service.ProductsAsync(request.ActorId, request.Page, request.PageSize, cancellationToken);
}
