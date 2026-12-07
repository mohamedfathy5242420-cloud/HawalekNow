using System.Text.Json.Serialization;

namespace HawalekNow.Application.Modules.Search.Models;

public sealed record SearchScopeDto(
    string Mode,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] Guid? AreaId,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] int? RadiusMeters);
