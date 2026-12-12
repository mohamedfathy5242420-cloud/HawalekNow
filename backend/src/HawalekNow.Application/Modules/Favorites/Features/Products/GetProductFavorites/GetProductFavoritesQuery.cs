using MediatR;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Application.Modules.Favorites.Models;

namespace HawalekNow.Application.Modules.Favorites.Features.Products.GetProductFavorites;

public sealed record GetProductFavoritesQuery(Guid ActorId, int Page = 1, int PageSize = 20) : IRequest<Result<FavoritePage>>;
