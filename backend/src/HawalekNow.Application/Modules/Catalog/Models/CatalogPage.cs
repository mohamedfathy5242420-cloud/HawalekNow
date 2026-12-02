using System.Collections.Immutable;

namespace HawalekNow.Application.Modules.Catalog.Models;

public sealed record CatalogPage<T>(ImmutableArray<T> Items, int Page, int PageSize, bool HasMore);
