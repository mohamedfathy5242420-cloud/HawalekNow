namespace HawalekNow.Application.Modules.Favorites.Contracts;

public sealed class FavoriteTargetCount
{
    public Guid TargetId { get; init; }
    public long Count { get; init; }
}
