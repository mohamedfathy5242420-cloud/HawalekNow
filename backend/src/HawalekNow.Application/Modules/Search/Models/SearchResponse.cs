using System.Text.Json.Serialization;

namespace HawalekNow.Application.Modules.Search.Models;

public sealed record SearchResponse(
    SearchScopeDto Scope,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] SearchPage<ProductSearchResult>? Products,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] SearchPage<StoreSearchResult>? Stores,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] SearchPage<CategorySearchResult>? Categories);
