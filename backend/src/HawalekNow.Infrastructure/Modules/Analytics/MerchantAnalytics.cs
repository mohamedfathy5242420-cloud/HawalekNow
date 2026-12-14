using HawalekNow.Application.Modules.Analytics.Abstractions;
using HawalekNow.Application.Modules.Analytics.Models;
using HawalekNow.Application.Modules.Catalog.Contracts;
using HawalekNow.Application.Modules.Favorites.Contracts;
using HawalekNow.Application.Modules.Identity.Contracts;
using HawalekNow.Application.Modules.Merchants.Contracts;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Domain.Modules.Analytics;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Modules.Analytics;

public sealed class MerchantAnalytics(HawalekDbContext context, IAccountAccess accounts, IStoreContentAccess stores,
    ICatalogAnalyticsSource catalog, IFavoriteCounts favorites, TimeProvider clock) : IMerchantAnalytics
{
    public async Task<Result<StoreAnalyticsDto>> StoreAsync(Guid actorId, Guid storeId, CancellationToken cancellationToken)
    {
        if (actorId == Guid.Empty || storeId == Guid.Empty)
            return Result<StoreAnalyticsDto>.Failure(new(ErrorKind.Validation));
        try
        {
            await using var transaction = await context.BeginAsync(cancellationToken);
            var access = await AuthorizeAsync(actorId, storeId, cancellationToken);
            if (!access.IsSuccess)
                return Result<StoreAnalyticsDto>.Failure(access.Error!);
            var counts = await CountsAsync(Events(storeId), cancellationToken);
            var productFavorites = await catalog.Products.Where(value => value.StoreId == storeId)
                .Join(favorites.Products, product => product.Id, favorite => favorite.TargetId, (_, favorite) => (long?)favorite.Count)
                .SumAsync(cancellationToken) ?? 0;
            var storeFavorites = await favorites.Stores.Where(value => value.TargetId == storeId)
                .Select(value => value.Count).SingleOrDefaultAsync(cancellationToken);
            var result = new StoreAnalyticsDto(storeId, counts, productFavorites, storeFavorites, clock.GetUtcNow());
            await transaction.CommitAsync(cancellationToken);
            return Result<StoreAnalyticsDto>.Success(result);
        }
        catch (SqlException error) when (error.Number is 1205 or 1222)
        {
            return Result<StoreAnalyticsDto>.Failure(new(ErrorKind.Conflict));
        }
    }

    public async Task<Result<ProductAnalyticsPage>> ProductsAsync(Guid actorId, Guid storeId, int page, int pageSize, CancellationToken cancellationToken)
    {
        if (actorId == Guid.Empty || storeId == Guid.Empty || page is < 1 or > 100000 || pageSize is < 1 or > 50)
            return Result<ProductAnalyticsPage>.Failure(new(ErrorKind.Validation));
        try
        {
            await using var transaction = await context.BeginAsync(cancellationToken);
            var access = await AuthorizeAsync(actorId, storeId, cancellationToken);
            if (!access.IsSuccess)
                return Result<ProductAnalyticsPage>.Failure(access.Error!);
            var source = catalog.Products.Where(value => value.StoreId == storeId);
            var total = await source.LongCountAsync(cancellationToken);
            var products = await source.OrderByDescending(value => value.CreatedAt).ThenBy(value => value.Id)
                .Skip((page - 1) * pageSize).Take(pageSize).ToArrayAsync(cancellationToken);
            var ids = products.Select(value => value.Id).ToArray();
            var counts = await Events(storeId).Where(value => value.TargetKind == AnalyticsTargetKind.Product && ids.Contains(value.TargetId))
                .GroupBy(value => value.TargetId).Select(group => new
                {
                    Id = group.Key,
                    Counts = new AnalyticsCounts(
                        group.LongCount(value => value.Counted && value.Kind == AnalyticsEventKind.SearchImpression),
                        group.LongCount(value => value.Counted && value.Kind == AnalyticsEventKind.ProductView),
                        0,
                        group.LongCount(value => value.Counted && value.Kind == AnalyticsEventKind.Phone),
                        group.LongCount(value => value.Counted && value.Kind == AnalyticsEventKind.WhatsApp),
                        group.LongCount(value => value.Counted && value.Kind == AnalyticsEventKind.ProductSave),
                        0,
                        group.LongCount(value => !value.Counted))
                }).ToDictionaryAsync(value => value.Id, value => value.Counts, cancellationToken);
            var current = await favorites.Products.Where(value => ids.Contains(value.TargetId))
                .ToDictionaryAsync(value => value.TargetId, value => value.Count, cancellationToken);
            var items = products.Select(value => new ProductAnalyticsDto(value.Id, value.Name, value.Status, value.IsHidden, value.IsDeleted,
                counts.GetValueOrDefault(value.Id) ?? new(), current.GetValueOrDefault(value.Id))).ToArray();
            var result = new ProductAnalyticsPage(storeId, items, page, pageSize, total, clock.GetUtcNow());
            await transaction.CommitAsync(cancellationToken);
            return Result<ProductAnalyticsPage>.Success(result);
        }
        catch (SqlException error) when (error.Number is 1205 or 1222)
        {
            return Result<ProductAnalyticsPage>.Failure(new(ErrorKind.Conflict));
        }
    }

    private IQueryable<AnalyticsEvent> Events(Guid storeId) => context.Set<AnalyticsEvent>().AsNoTracking().Where(value => value.StoreId == storeId);

    private async Task<Result> AuthorizeAsync(Guid actorId, Guid storeId, CancellationToken cancellationToken)
    {
        // Hold Identity's current-state lock through the owner check and SQL reads, even for direct service callers.
        if (await accounts.FindForMutationAsync(actorId, cancellationToken) is not { AccountType: "Merchant", EmailConfirmed: true, IsActive: true })
            return Result.Failure(new(ErrorKind.Forbidden));
        var owned = await stores.OwnerAsync(actorId, storeId, false, cancellationToken);
        return owned.IsSuccess ? Result.Success() : Result.Failure(owned.Error!);
    }

    private static async Task<AnalyticsCounts> CountsAsync(IQueryable<AnalyticsEvent> events, CancellationToken cancellationToken) =>
        await events.GroupBy(_ => 1).Select(group => new AnalyticsCounts(
            group.LongCount(value => value.Counted && value.Kind == AnalyticsEventKind.SearchImpression),
            group.LongCount(value => value.Counted && value.Kind == AnalyticsEventKind.ProductView),
            group.LongCount(value => value.Counted && value.Kind == AnalyticsEventKind.StoreView),
            group.LongCount(value => value.Counted && value.Kind == AnalyticsEventKind.Phone),
            group.LongCount(value => value.Counted && value.Kind == AnalyticsEventKind.WhatsApp),
            group.LongCount(value => value.Counted && value.Kind == AnalyticsEventKind.ProductSave),
            group.LongCount(value => value.Counted && value.Kind == AnalyticsEventKind.StoreSave),
            group.LongCount(value => !value.Counted))).SingleOrDefaultAsync(cancellationToken) ?? new();
}
