namespace HawalekNow.Application.Modules.Search.Models;

public sealed record SearchOptions(
    string? Text = null,
    double? Latitude = null,
    double? Longitude = null,
    Guid? AreaId = null,
    string Sort = "Relevance",
    int Page = 1,
    int PageSize = 20,
    Guid? CategoryId = null,
    string Kind = "All");
