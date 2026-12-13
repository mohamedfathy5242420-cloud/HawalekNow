using HawalekNow.Application.Modules.Favorites.Abstractions;
using HawalekNow.Application.Modules.Favorites.Models;
using HawalekNow.Application.Shared.Results;

namespace HawalekNow.IntegrationTests.Fixtures.FoundationFavoritePorts;

internal sealed class UnusedFavorites : IFavoriteService
{
    public Task<Result> SetProductAsync(Guid actorId, Guid targetId, bool saved, CancellationToken cancellationToken) => throw Unused();
    public Task<Result<FavoritePage>> ProductsAsync(Guid actorId, int page, int pageSize, CancellationToken cancellationToken) => throw Unused();
    public Task<Result> SetStoreAsync(Guid actorId, Guid targetId, bool saved, CancellationToken cancellationToken) => throw Unused();
    public Task<Result<FavoritePage>> StoresAsync(Guid actorId, int page, int pageSize, CancellationToken cancellationToken) => throw Unused();
    private static InvalidOperationException Unused() => new("An isolated foundation test invoked a business port.");
}
