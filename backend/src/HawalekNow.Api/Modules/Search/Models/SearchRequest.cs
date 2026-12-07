using HawalekNow.Application.Modules.Search.Models;

namespace HawalekNow.Api.Modules.Search.Models;

public sealed class SearchRequest
{
    public string? Text { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public Guid? AreaId { get; set; }
    public string Sort { get; set; } = "Relevance";
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public Guid? CategoryId { get; set; }
    public string Kind { get; set; } = "All";

    public SearchOptions ToOptions() => new(Text, Latitude, Longitude, AreaId, Sort, Page, PageSize, CategoryId, Kind);
}
