
namespace HawalekNow.Application.Modules.Catalog.Models;

public sealed record ProductListingDto(
    Guid Id,
    Guid BranchId,
    decimal Price,
    string Availability,
    DateTimeOffset LastUpdatedAt,
    string RowVersion);
