using System.Collections.Immutable;

namespace HawalekNow.Application.Modules.Locations.Models;

public sealed record LocationPage<T>(ImmutableArray<T> Items, int Page, int PageSize, bool HasMore);
