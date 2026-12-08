using System.Text.Json.Serialization;

namespace HawalekNow.Application.Modules.Search.Models;

public sealed record StoreSearchResult(
    Guid StoreId,
    string Name,
    int BranchCount,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] double? DistanceMeters);
