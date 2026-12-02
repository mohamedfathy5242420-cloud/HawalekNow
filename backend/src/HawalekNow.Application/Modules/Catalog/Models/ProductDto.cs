using System.Collections.Immutable;

namespace HawalekNow.Application.Modules.Catalog.Models;

public sealed record ProductDto(
    Guid Id,
    Guid StoreId,
    Guid? CategoryId,
    string Name,
    string Details,
    string? Notes,
    string Status,
    DateTimeOffset CreatedAt,
    DateTimeOffset LastUpdatedAt,
    string RowVersion,
    ImmutableArray<ProductImageDto> Images,
    ImmutableArray<ProductListingDto> Listings,
    DateTimeOffset? DeletedAt = null,
    DateTimeOffset? PurgeAt = null,
    bool IsHidden = false,
    string? HiddenReason = null);
