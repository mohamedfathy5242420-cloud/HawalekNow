namespace HawalekNow.Infrastructure.Modules.Search;

public static class SearchOrdering
{
    public static IOrderedQueryable<ProductSearchCandidate> Apply(IQueryable<ProductSearchCandidate> candidates, string sort)
    {
        // D027 explicitly places Unavailable last for every requested sort. Among the
        // remaining results, relevance/distance precede Available versus Limited.
        var availableFirst = candidates.OrderBy(value => value.Availability == 3 ? 1 : 0);
        var ordered = sort switch
        {
            "Nearest" => availableFirst.ThenBy(value => value.DistanceMeters).ThenByDescending(value => value.Score),
            "PriceAscending" => availableFirst.ThenBy(value => value.Price).ThenByDescending(value => value.Score).ThenBy(value => value.DistanceMeters),
            "PriceDescending" => availableFirst.ThenByDescending(value => value.Price).ThenByDescending(value => value.Score).ThenBy(value => value.DistanceMeters),
            _ => availableFirst.ThenByDescending(value => value.Score).ThenBy(value => value.DistanceMeters)
        };
        return ordered.ThenBy(value => value.Availability).ThenByDescending(value => value.LastUpdatedAt)
            .ThenBy(value => value.ProductId).ThenBy(value => value.BranchId).ThenBy(value => value.ListingId);
    }
}
