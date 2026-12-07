using System.Text.Json.Serialization;

namespace HawalekNow.Application.Modules.Search.Models;

public sealed record SearchSettingsWrite(
    [property: JsonRequired] bool ShowUnavailable,
    [property: JsonRequired] string RowVersion,
    [property: JsonRequired] string Reason);
