
namespace HawalekNow.Application.Modules.Catalog.Models;

public sealed record PublicProductListingDto(
    Guid BranchId,
    decimal Price,
    string Availability,
    DateTimeOffset LastUpdatedAt);
