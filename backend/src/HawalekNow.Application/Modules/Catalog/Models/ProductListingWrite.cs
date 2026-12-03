
namespace HawalekNow.Application.Modules.Catalog.Models;

public sealed record ProductListingWrite(
    string ProductRowVersion,
    decimal? Price,
    string Availability,
    string? ListingRowVersion = null);
