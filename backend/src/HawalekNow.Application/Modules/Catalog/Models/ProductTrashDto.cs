using System.Collections.Immutable;

namespace HawalekNow.Application.Modules.Catalog.Models;

public sealed record ProductTrashDto(
    Guid Id,
    Guid StoreId,
    string Name,
    string Status,
    DateTimeOffset DeletedAt,
    DateTimeOffset PurgeAt,
    string RowVersion,
    ImmutableArray<ProductImageDto> Images);
