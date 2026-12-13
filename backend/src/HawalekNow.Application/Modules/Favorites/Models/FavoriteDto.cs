namespace HawalekNow.Application.Modules.Favorites.Models;

public sealed record FavoriteDto(Guid TargetId, DateTimeOffset SavedAt, bool Available, string? Name);
