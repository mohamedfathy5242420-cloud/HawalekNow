using HawalekNow.Application.Modules.Favorites.Models;
using HawalekNow.Application.Shared.Results;

namespace HawalekNow.Application.Modules.Favorites.Abstractions;

public interface IFavoriteService
{
    Task<Result> SetStoreAsync(Guid actorId, Guid targetId, bool saved, CancellationToken cancellationToken);
    Task<Result<FavoritePage>> StoresAsync(Guid actorId, int page, int pageSize, CancellationToken cancellationToken);
    Task<Result> SetProductAsync(Guid actorId, Guid targetId, bool saved, CancellationToken cancellationToken);
    Task<Result<FavoritePage>> ProductsAsync(Guid actorId, int page, int pageSize, CancellationToken cancellationToken);
}
