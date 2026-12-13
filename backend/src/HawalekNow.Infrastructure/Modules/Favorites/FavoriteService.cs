using System.Collections.Immutable;
using HawalekNow.Application.Modules.Merchants.Contracts;
using HawalekNow.Application.Modules.Catalog.Contracts;
using HawalekNow.Application.Modules.Favorites.Abstractions;
using HawalekNow.Application.Modules.Favorites.Models;
using HawalekNow.Application.Modules.Identity.Contracts;
using HawalekNow.Application.Modules.Analytics.Contracts;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Domain.Modules.Favorites;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Modules.Favorites;

public sealed class FavoriteService(HawalekDbContext context, IAccountAccess accounts, IProductInteractions products, IStoreInteractions stores,
    TimeProvider clock, IAnalyticsFavoriteCapture analytics) : IFavoriteService
{
    public async Task<Result> SetProductAsync(Guid actorId, Guid targetId, bool saved, CancellationToken cancellationToken)
    {
        if (actorId == Guid.Empty || targetId == Guid.Empty)
            return Result.Failure(new(ErrorKind.Validation));
        try
        {
            await using var transaction = await context.BeginAsync(cancellationToken);
            if (!Customer(await accounts.FindForMutationAsync(actorId, cancellationToken)))
                return Result.Failure(new(ErrorKind.Forbidden));
            // Identity's transaction-owned lock serializes mutations for this owner, including absent rows.
            var existing = await context.Set<ProductFavorite>().SingleOrDefaultAsync(value => value.OwnerId == actorId && value.TargetId == targetId, cancellationToken);
            if (saved && existing is null)
            {
                var target = await products.PublicAsync(targetId, cancellationToken);
                if (target is null)
                    return Result.Failure(new(ErrorKind.NotFound));
                context.Add(ProductFavorite.Create(actorId, targetId, clock.GetUtcNow()));
                await analytics.SaveInsideTransactionAsync(actorId, targetId, "Product", target.StoreId, cancellationToken);
            }
            else if (!saved && existing is not null)
                context.Remove(existing);
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Result.Success();
        }
        catch (DbUpdateException)
        {
            context.ChangeTracker.Clear();
            return Result.Failure(new(ErrorKind.Conflict));
        }
        catch (SqlException error) when (error.Number is 1205 or 1222 or 51003)
        {
            context.ChangeTracker.Clear();
            return Result.Failure(new(ErrorKind.Conflict));
        }
    }

    public async Task<Result<FavoritePage>> ProductsAsync(Guid actorId, int page, int pageSize, CancellationToken cancellationToken)
    {
        if (actorId == Guid.Empty || page is < 1 or > 100000 || pageSize is < 1 or > 50)
            return Result<FavoritePage>.Failure(new(ErrorKind.Validation));
        if (!Customer(await accounts.FindAsync(actorId, cancellationToken)))
            return Result<FavoritePage>.Failure(new(ErrorKind.Forbidden));
        var rows = await context.Set<ProductFavorite>().AsNoTracking().Where(value => value.OwnerId == actorId)
            .OrderBy(value => value.SavedAt).ThenBy(value => value.TargetId)
            .Skip((page - 1) * pageSize).Take(pageSize + 1).ToListAsync(cancellationToken);
        var items = ImmutableArray.CreateBuilder<FavoriteDto>();
        foreach (var row in rows.Take(pageSize))
        {
            var target = await products.PublicAsync(row.TargetId, cancellationToken);
            items.Add(new(row.TargetId, row.SavedAt, target is not null, target?.Name));
        }
        return Result<FavoritePage>.Success(new(items.ToImmutable(), page, pageSize, rows.Count > pageSize));
    }

    public async Task<Result> SetStoreAsync(Guid actorId, Guid targetId, bool saved, CancellationToken cancellationToken)
    {
        if (actorId == Guid.Empty || targetId == Guid.Empty)
            return Result.Failure(new(ErrorKind.Validation));
        try
        {
            await using var transaction = await context.BeginAsync(cancellationToken);
            if (!Customer(await accounts.FindForMutationAsync(actorId, cancellationToken)))
                return Result.Failure(new(ErrorKind.Forbidden));
            // Identity's transaction-owned lock serializes mutations for this owner, including absent rows.
            var existing = await context.Set<StoreFavorite>().SingleOrDefaultAsync(value => value.OwnerId == actorId && value.TargetId == targetId, cancellationToken);
            if (saved && existing is null)
            {
                var target = await stores.PublicAsync(targetId, cancellationToken);
                if (target is null)
                    return Result.Failure(new(ErrorKind.NotFound));
                context.Add(StoreFavorite.Create(actorId, targetId, clock.GetUtcNow()));
                await analytics.SaveInsideTransactionAsync(actorId, targetId, "Store", target.StoreId, cancellationToken);
            }
            else if (!saved && existing is not null)
                context.Remove(existing);
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Result.Success();
        }
        catch (DbUpdateException)
        {
            context.ChangeTracker.Clear();
            return Result.Failure(new(ErrorKind.Conflict));
        }
        catch (SqlException error) when (error.Number is 1205 or 1222 or 51003)
        {
            context.ChangeTracker.Clear();
            return Result.Failure(new(ErrorKind.Conflict));
        }
    }

    public async Task<Result<FavoritePage>> StoresAsync(Guid actorId, int page, int pageSize, CancellationToken cancellationToken)
    {
        if (actorId == Guid.Empty || page is < 1 or > 100000 || pageSize is < 1 or > 50)
            return Result<FavoritePage>.Failure(new(ErrorKind.Validation));
        if (!Customer(await accounts.FindAsync(actorId, cancellationToken)))
            return Result<FavoritePage>.Failure(new(ErrorKind.Forbidden));
        var rows = await context.Set<StoreFavorite>().AsNoTracking().Where(value => value.OwnerId == actorId)
            .OrderBy(value => value.SavedAt).ThenBy(value => value.TargetId)
            .Skip((page - 1) * pageSize).Take(pageSize + 1).ToListAsync(cancellationToken);
        var items = ImmutableArray.CreateBuilder<FavoriteDto>();
        foreach (var row in rows.Take(pageSize))
        {
            var target = await stores.PublicAsync(row.TargetId, cancellationToken);
            items.Add(new(row.TargetId, row.SavedAt, target is not null, target?.Name));
        }
        return Result<FavoritePage>.Success(new(items.ToImmutable(), page, pageSize, rows.Count > pageSize));
    }

    private static bool Customer(AccountAccessInfo? account) => account is { AccountType: "Customer", EmailConfirmed: true, IsActive: true };
}
