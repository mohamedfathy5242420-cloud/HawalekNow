using System.Collections.Immutable;
using System.Data;
using HawalekNow.Application.Modules.Catalog.Contracts;
using HawalekNow.Application.Modules.Locations.Contracts;
using HawalekNow.Application.Modules.Merchants.Contracts;
using HawalekNow.Application.Modules.Search.Abstractions;
using HawalekNow.Application.Modules.Search.Models;
using HawalekNow.Application.Modules.Search.Validation;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Domain.Modules.Search;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Modules.Search;

public sealed class SearchService(
    HawalekDbContext context,
    ICatalogSearchSource catalog,
    IMerchantSearchSource merchants,
    ILocationSearchSource locations,
    SearchMatcher matcher) : ISearchService
{
    public async Task<Result<SearchPage<ProductSearchResult>>> SearchAsync(SearchOptions options, CancellationToken cancellationToken)
    {
        if (!SearchInput.Valid(options) || options.Kind is not ("All" or "Products"))
            return Result<SearchPage<ProductSearchResult>>.Failure(new(ErrorKind.Validation));
        await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.RepeatableRead, cancellationToken);
        try
        {
            var read = await ReadAsync(options, cancellationToken);
            var result = await ProductsAsync(read.Products, options, cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Result<SearchPage<ProductSearchResult>>.Success(result);
        }
        catch (ArgumentException)
        {
            return Result<SearchPage<ProductSearchResult>>.Failure(new(ErrorKind.Validation));
        }
    }

    public async Task<Result<SearchResponse>> DiscoverAsync(SearchOptions options, CancellationToken cancellationToken)
    {
        if (!SearchInput.Valid(options))
            return Result<SearchResponse>.Failure(new(ErrorKind.Validation));
        // All selected tabs share one read transaction. Category-path and synonym reads
        // cannot be revoked between their eligibility check and the buffered pages.
        await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.RepeatableRead, cancellationToken);
        try
        {
            var read = await ReadAsync(options, cancellationToken);
            var products = options.Kind is "All" or "Products" ? await ProductsAsync(read.Products, options, cancellationToken) : null;
            var stores = options.Kind is "All" or "Stores" ? await StoresAsync(read, options, cancellationToken) : null;
            var categories = options.Kind is "All" or "Categories" ? await CategoriesAsync(read, options, cancellationToken) : null;
            var scope = new SearchScopeDto(options.AreaId is null ? "Precise" : "Area", options.AreaId, options.AreaId is null ? 1000 : null);
            await transaction.CommitAsync(cancellationToken);
            return Result<SearchResponse>.Success(new(scope, products, stores, categories));
        }
        catch (ArgumentException)
        {
            return Result<SearchResponse>.Failure(new(ErrorKind.Validation));
        }
    }

    private async Task<SearchReadData> ReadAsync(SearchOptions options, CancellationToken cancellationToken)
    {
        // Shared readers and exclusive projection writers avoid inverse document-lock
        // acquisition across the Products/Stores/Categories pages in a read transaction.
        await SearchIndexLock.AcquireAsync(context, false, cancellationToken);
        var showUnavailable = await context.Set<SearchSettings>().AsNoTracking().Where(value => value.Id == SearchSettings.SingletonId)
            .Select(value => value.ShowUnavailable).SingleAsync(cancellationToken);
        var categories = await catalog.CategoriesAsync(cancellationToken);
        var categoryIds = categories.Where(value => value.Eligible &&
            (options.CategoryId == null || value.AncestorIds.Contains(options.CategoryId.Value))).Select(value => value.Id).ToArray();
        var matches = await matcher.MatchAsync(options.Text, cancellationToken);
        var places = from place in merchants.Places(options.Latitude, options.Longitude)
                     join area in locations.ActiveAreas on new { Id = place.AreaId, place.CityId, place.GovernorateId } equals new { area.Id, area.CityId, area.GovernorateId }
                     where catalog.ActiveActivityIds.Contains(place.ActivityId) &&
                         ((options.AreaId == null && place.DistanceMeters <= 1000) || (options.AreaId != null && area.Id == options.AreaId))
                     select place;
        var localMatches = context.Set<SearchDocument>().AsNoTracking().Where(value => value.Kind == "Product")
            .Select(value => new SearchMatch { SourceId = value.SourceId, Kind = value.Kind, Score = 0 });
        var scopedPlaces = SearchScopeSnapshot.Query(context, await places.ToArrayAsync(cancellationToken));
        return new(categories, matches, scopedPlaces, Candidates(matches, scopedPlaces, categoryIds, showUnavailable), Candidates(localMatches, scopedPlaces, categoryIds, showUnavailable));
    }

    private IQueryable<ProductSearchCandidate> Candidates(IQueryable<SearchMatch> matches, IQueryable<SearchPlaceSnapshot> places, Guid[] categoryIds, bool showUnavailable) =>
        from match in matches
        join product in catalog.Products on match.SourceId equals product.Id
        join listing in catalog.Listings on product.Id equals listing.ProductId
        join place in places on new { listing.BranchId, listing.StoreId } equals new { place.BranchId, place.StoreId }
        where match.Kind == "Product" && product.StoreId == listing.StoreId && product.ActivityId == place.ActivityId && categoryIds.Contains(product.CategoryId) &&
            (showUnavailable || listing.Availability != 3)
        select new ProductSearchCandidate
        {
            ProductId = product.Id,
            ListingId = listing.Id,
            StoreId = place.StoreId,
            BranchId = place.BranchId,
            CategoryId = product.CategoryId,
            Name = product.Name,
            StoreName = place.StoreName,
            BranchName = place.BranchName,
            AreaId = place.AreaId,
            Price = listing.Price,
            Availability = listing.Availability,
            LastUpdatedAt = product.LastUpdatedAt > listing.LastUpdatedAt ? product.LastUpdatedAt : listing.LastUpdatedAt,
            DistanceMeters = place.DistanceMeters,
            Score = match.Score
        };

    private async Task<SearchPage<ProductSearchResult>> ProductsAsync(IQueryable<ProductSearchCandidate> candidates, SearchOptions options, CancellationToken cancellationToken)
    {
        var rows = await SearchOrdering.Apply(candidates, options.Sort)
            .Skip((options.Page - 1) * options.PageSize).Take(options.PageSize + 1).ToArrayAsync(cancellationToken);
        // Read images only for the returned page. The repeatable read transaction keeps
        // these products eligible after the candidate query.
        var productIds = rows.Take(options.PageSize).Select(value => value.ProductId).Distinct().ToArray();
        var images = productIds.Length == 0
            ? []
            : await catalog.Products.Where(value => productIds.Contains(value.Id))
                .ToDictionaryAsync(value => value.Id, value => value.PrimaryImageId, cancellationToken);
        var items = rows.Take(options.PageSize).Select(value => new ProductSearchResult(
            value.ProductId,
            value.ListingId,
            value.StoreId,
            value.BranchId,
            value.CategoryId,
            value.Name,
            value.StoreName,
            value.BranchName,
            value.AreaId,
            value.Price,
            value.Availability switch { 1 => "Available", 2 => "Limited", _ => "Unavailable" },
            value.LastUpdatedAt,
            images[value.ProductId],
            value.DistanceMeters)).ToImmutableArray();
        return new(items, options.Page, options.PageSize, rows.Length > options.PageSize);
    }

    private static async Task<SearchPage<StoreSearchResult>> StoresAsync(SearchReadData read, SearchOptions options, CancellationToken cancellationToken)
    {
        var candidates = from match in read.Matches
                         join place in read.Places on match.SourceId equals place.StoreId
                         where match.Kind == "Store" && (options.CategoryId == null || read.LocalProducts.Any(product => product.StoreId == place.StoreId))
                         group place by new { place.StoreId, place.StoreName, match.Score } into places
                         select new StoreSearchCandidate
                         {
                             StoreId = places.Key.StoreId,
                             Name = places.Key.StoreName,
                             Score = places.Key.Score,
                             BranchCount = places.Count(),
                             DistanceMeters = places.Min(value => value.DistanceMeters)
                         };
        var ordered = options.Sort == "Nearest"
            ? candidates.OrderBy(value => value.DistanceMeters).ThenByDescending(value => value.Score)
            : candidates.OrderByDescending(value => value.Score).ThenBy(value => value.DistanceMeters);
        var rows = await ordered.ThenBy(value => value.StoreId).Skip((options.Page - 1) * options.PageSize).Take(options.PageSize + 1).ToArrayAsync(cancellationToken);
        return new(rows.Take(options.PageSize).Select(value => new StoreSearchResult(value.StoreId, value.Name, value.BranchCount, value.DistanceMeters)).ToImmutableArray(), options.Page, options.PageSize, rows.Length > options.PageSize);
    }

    private static async Task<SearchPage<CategorySearchResult>> CategoriesAsync(SearchReadData read, SearchOptions options, CancellationToken cancellationToken)
    {
        var references = read.Categories.Where(value => value.Eligible).ToDictionary(value => value.Id);
        var local = await read.LocalProducts.GroupBy(value => value.CategoryId)
            .Select(group => new CategoryDistance { CategoryId = group.Key, DistanceMeters = group.Min(value => value.DistanceMeters) }).ToArrayAsync(cancellationToken);
        var distances = new Dictionary<Guid, double?>();
        foreach (var row in local)
        {
            if (!references.TryGetValue(row.CategoryId, out var category))
                continue;
            foreach (var ancestor in category.AncestorIds)
            {
                if (!distances.TryGetValue(ancestor, out var current) || row.DistanceMeters < current)
                    distances[ancestor] = row.DistanceMeters;
            }
        }
        var ids = distances.Keys.ToArray();
        var rows = await read.Matches.Where(value => value.Kind == "Category" && ids.Contains(value.SourceId)).ToArrayAsync(cancellationToken);
        // One aggregate row per local category, rather than all product/listing rows.
        // Administrative tree size remains a measured scaling limit of this first version.
        var ordered = options.Sort == "Nearest"
            ? rows.OrderBy(value => distances[value.SourceId]).ThenByDescending(value => value.Score)
            : rows.OrderByDescending(value => value.Score).ThenBy(value => distances[value.SourceId]);
        var page = ordered.ThenBy(value => value.SourceId).Skip((options.Page - 1) * options.PageSize).Take(options.PageSize + 1).ToArray();
        var items = page.Take(options.PageSize).Select(value => references[value.SourceId])
            .Select(value => new CategorySearchResult(value.Id, value.ActivityId, value.NameAr, value.NameEn)).ToImmutableArray();
        return new(items, options.Page, options.PageSize, page.Length > options.PageSize);
    }
}
