using HawalekNow.Application.Modules.Analytics.Abstractions;
using HawalekNow.Application.Modules.Analytics.Contracts;
using HawalekNow.Application.Modules.Analytics.Models;
using HawalekNow.Application.Modules.Analytics.Validation;
using HawalekNow.Application.Modules.Catalog.Contracts;
using HawalekNow.Application.Modules.Identity.Contracts;
using HawalekNow.Application.Modules.Merchants.Contracts;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Domain.Modules.Analytics;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Modules.Analytics;

public sealed class AnalyticsCapture(HawalekDbContext context, IAccountAccess accounts, IProductInteractions products,
    IStoreInteractions stores, TimeProvider clock) : IAnalyticsCapture, IAnalyticsFavoriteCapture
{
    public async Task<Result> CaptureAsync(AnalyticsActor actor, AnalyticsWrite value, CancellationToken cancellationToken)
    {
        if (actor.Id == Guid.Empty || !AnalyticsInput.Valid(value))
            return Result.Failure(new(ErrorKind.Validation));
        AnalyticsInput.TryKinds(value.EventType, value.TargetType, out var kind, out var targetKind);
        try
        {
            await using var transaction = await context.BeginAsync(cancellationToken);
            if (!actor.Anonymous && await accounts.FindForMutationAsync(actor.Id, cancellationToken) is not
                ({ AccountType: "Customer", IsActive: true } or { EmailConfirmed: true, IsActive: true }))
                return Result.Failure(new(ErrorKind.Forbidden));
            var store = await TargetAsync(value.TargetId, targetKind, cancellationToken);
            if (store is null)
                return Result.Failure(new(ErrorKind.NotFound));
            if (!actor.Anonymous && store.OwnerUserId == actor.Id)
                return Result.Success();
            var actorKey = AnalyticsActorKey.Create(actor);
            var receipt = AnalyticsActorKey.CreateReceipt(actorKey, value.EventId);
            await LockAsync(actorKey, targetKind, value.TargetId, kind, cancellationToken);
            var existing = await context.Set<AnalyticsEvent>().AsNoTracking()
                .SingleOrDefaultAsync(entry => entry.ActorKey == actorKey && entry.RequestId == receipt, cancellationToken);
            if (existing is not null)
                return existing.Kind == kind && existing.TargetKind == targetKind && existing.TargetId == value.TargetId
                    ? Result.Success() : Result.Failure(new(ErrorKind.Conflict));
            DateTimeOffset? previous = null;
            if (AnalyticsDeduplication.Window(kind) is not null)
                previous = await context.Set<AnalyticsEvent>().AsNoTracking()
                    .Where(entry => entry.ActorKey == actorKey && entry.TargetKind == targetKind && entry.TargetId == value.TargetId && entry.Kind == kind && entry.Counted)
                    .OrderByDescending(entry => entry.OccurredAt)
                    .Select(entry => (DateTimeOffset?)entry.OccurredAt).FirstOrDefaultAsync(cancellationToken);
            var now = clock.GetUtcNow();
            context.Add(AnalyticsEvent.Capture(receipt, actorKey, actor.Anonymous, kind, targetKind, value.TargetId, store.StoreId, now,
                AnalyticsDeduplication.ShouldCount(kind, previous, now)));
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Result.Success();
        }
        catch (DbUpdateException)
        {
            context.ChangeTracker.Clear();
            return Result.Failure(new(ErrorKind.Conflict));
        }
        catch (SqlException error) when (error.Number is 1205 or 1222 or 51041)
        {
            context.ChangeTracker.Clear();
            return Result.Failure(new(ErrorKind.Conflict));
        }
    }

    public Task SaveInsideTransactionAsync(Guid actorId, Guid targetId, string targetKind, Guid storeId, CancellationToken cancellationToken)
    {
        if (context.Database.CurrentTransaction is null)
            throw new InvalidOperationException("Favorite analytics requires the favorite's SQL transaction.");
        if (actorId == Guid.Empty || targetId == Guid.Empty || storeId == Guid.Empty || targetKind is not ("Product" or "Store") || targetKind == "Store" && targetId != storeId)
            throw new ArgumentException("A trusted favorite target and owner are required.");
        var target = targetKind == "Product" ? AnalyticsTargetKind.Product : AnalyticsTargetKind.Store;
        var kind = target == AnalyticsTargetKind.Product ? AnalyticsEventKind.ProductSave : AnalyticsEventKind.StoreSave;
        // Favorites supplies the account-locked customer and freshly resolved target facts.
        cancellationToken.ThrowIfCancellationRequested();
        context.Add(AnalyticsEvent.Capture(Guid.CreateVersion7(), AnalyticsActorKey.Create(new(actorId, false)), false, kind, target, targetId, storeId, clock.GetUtcNow()));
        return Task.CompletedTask;
    }

    private async Task<StoreInteractionInfo?> TargetAsync(Guid id, AnalyticsTargetKind target, CancellationToken cancellationToken)
    {
        if (target == AnalyticsTargetKind.Store)
            return await stores.PublicAsync(id, cancellationToken);
        var product = await products.PublicAsync(id, cancellationToken);
        return product is null ? null : await stores.PublicAsync(product.StoreId, cancellationToken);
    }

    private Task LockAsync(string actorKey, AnalyticsTargetKind target, Guid targetId, AnalyticsEventKind kind, CancellationToken cancellationToken) =>
        context.Database.ExecuteSqlInterpolatedAsync($"""
            DECLARE @result int;
            EXEC @result = sys.sp_getapplock @Resource={"analytics:" + actorKey + ":" + (int)target + ":" + targetId.ToString("N") + ":" + (int)kind},
                @LockMode=N'Exclusive', @LockOwner=N'Transaction', @LockTimeout=10000;
            IF @result < 0 THROW 51041, N'Analytics lock unavailable.', 1;
            """, cancellationToken);
}
