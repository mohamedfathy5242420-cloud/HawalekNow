using System.Collections.Immutable;

namespace HawalekNow.Application.Modules.Search.Models;

public sealed record SearchPage<T>(ImmutableArray<T> Items, int Page, int PageSize, bool HasMore);
