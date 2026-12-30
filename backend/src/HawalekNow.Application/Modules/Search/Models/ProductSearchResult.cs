using System.Text.Json.Serialization;

namespace HawalekNow.Application.Modules.Search.Models;

public sealed record ProductSearchResult(
    Guid ProductId,
    Guid ListingId,
    Guid StoreId,
    Guid BranchId,
    Guid CategoryId,
    string Name,
    string StoreName,
    string BranchName,
    Guid AreaId,
    decimal Price,
    string Availability,
    DateTimeOffset LastUpdatedAt,
    Guid ImageId,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] double? DistanceMeters);
