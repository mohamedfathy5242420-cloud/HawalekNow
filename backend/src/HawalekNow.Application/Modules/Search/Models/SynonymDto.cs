using System.Collections.Immutable;

namespace HawalekNow.Application.Modules.Search.Models;

public sealed record SynonymDto(
    Guid Id,
    string NameAr,
    string NameEn,
    bool IsActive,
    ImmutableArray<string> Terms,
    string RowVersion);
