using HawalekNow.Application.Modules.Search.Models;
using HawalekNow.Domain.Modules.Search;

namespace HawalekNow.Application.Modules.Search.Validation;

public static class SearchInput
{
    public static bool Valid(SearchOptions? value) => value is not null && SearchExpression.Valid(value.Text) && Scope(value) &&
        value.Sort is "Relevance" or "Nearest" or "PriceAscending" or "PriceDescending" &&
        value.Page is >= 1 and <= 100000 && value.PageSize is >= 1 and <= 50 && value.CategoryId != Guid.Empty &&
        value.Kind is "All" or "Products" or "Stores" or "Categories" &&
        !(value.Kind is "Stores" or "Categories" && value.Sort is "PriceAscending" or "PriceDescending");

    private static bool Scope(SearchOptions value)
    {
        if (value.AreaId is { } areaId)
            return areaId != Guid.Empty && value.Latitude is null && value.Longitude is null && value.Sort != "Nearest";
        return value.Latitude is { } latitude && value.Longitude is { } longitude &&
            double.IsFinite(latitude) && double.IsFinite(longitude) && latitude is >= -90 and <= 90 && longitude is >= -180 and <= 180;
    }
}
