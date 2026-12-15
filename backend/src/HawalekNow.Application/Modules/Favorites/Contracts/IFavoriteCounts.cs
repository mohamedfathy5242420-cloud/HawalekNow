namespace HawalekNow.Application.Modules.Favorites.Contracts;

// Aggregate counts only. No favorite owner or individual activity crosses the module boundary.
public interface IFavoriteCounts
{
    IQueryable<FavoriteTargetCount> Products { get; }
    IQueryable<FavoriteTargetCount> Stores { get; }
}
