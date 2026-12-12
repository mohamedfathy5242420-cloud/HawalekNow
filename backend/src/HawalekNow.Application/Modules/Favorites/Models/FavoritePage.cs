using System.Collections.Immutable;

namespace HawalekNow.Application.Modules.Favorites.Models;

public sealed record FavoritePage(ImmutableArray<FavoriteDto> Items, int Page, int PageSize, bool HasMore);
