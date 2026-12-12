namespace HawalekNow.Domain.Modules.Favorites;

public sealed class StoreFavorite
{
    public Guid OwnerId { get; private set; }
    public Guid TargetId { get; private set; }
    public DateTimeOffset SavedAt { get; private set; }
    private StoreFavorite() { }
    public static StoreFavorite Create(Guid ownerId, Guid targetId, DateTimeOffset now)
    {
        if (ownerId == Guid.Empty || targetId == Guid.Empty)
            throw new ArgumentException("A favorite requires an owner and target.");
        return new() { OwnerId = ownerId, TargetId = targetId, SavedAt = now.ToUniversalTime() };
    }
}
