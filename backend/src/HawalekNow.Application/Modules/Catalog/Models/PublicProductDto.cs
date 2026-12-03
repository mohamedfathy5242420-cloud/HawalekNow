using System.Collections.Immutable;

namespace HawalekNow.Application.Modules.Catalog.Models;

public sealed record PublicProductDto(
    Guid Id,
    Guid StoreId,
    Guid CategoryId,
    string Name,
    string Details,
    string? Notes,
    DateTimeOffset LastUpdatedAt,
    ImmutableArray<ProductImageDto> Images,
    ImmutableArray<PublicProductListingDto> Listings);
