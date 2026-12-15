using HawalekNow.Application.Modules.Favorites.Contracts;
using HawalekNow.Domain.Modules.Favorites;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Modules.Favorites;

public sealed class FavoriteCounts(HawalekDbContext context) : IFavoriteCounts
{
    public IQueryable<FavoriteTargetCount> Products => context.Set<ProductFavorite>().AsNoTracking()
        .GroupBy(value => value.TargetId).Select(group => new FavoriteTargetCount { TargetId = group.Key, Count = group.LongCount() });
    public IQueryable<FavoriteTargetCount> Stores => context.Set<StoreFavorite>().AsNoTracking()
        .GroupBy(value => value.TargetId).Select(group => new FavoriteTargetCount { TargetId = group.Key, Count = group.LongCount() });
}
