using System.Collections.Immutable;

namespace HawalekNow.Application.Modules.Search.Models;

public sealed record SynonymPage(ImmutableArray<SynonymDto> Items, int Page, int PageSize, bool HasMore);
