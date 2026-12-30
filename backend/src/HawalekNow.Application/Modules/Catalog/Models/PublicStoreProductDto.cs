using System.Collections.Immutable;

namespace HawalekNow.Application.Modules.Catalog.Models;

public sealed record PublicStoreProductDto(
    Guid Id,
    Guid CategoryId,
    string Name,
    Guid ImageId,
    DateTimeOffset LastUpdatedAt,
    ImmutableArray<PublicProductListingDto> Listings);
