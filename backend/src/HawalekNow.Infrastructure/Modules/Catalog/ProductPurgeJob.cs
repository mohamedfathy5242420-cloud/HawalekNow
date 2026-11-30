using Hangfire;
using HawalekNow.Application.Modules.Merchants.Contracts;
using HawalekNow.Application.Shared.Messaging;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Shared.Auditing;
using HawalekNow.Infrastructure.Shared.Messaging;
using HawalekNow.Infrastructure.Shared.Persistence;
using HawalekNow.Infrastructure.Shared.Storage;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Modules.Catalog;

public sealed record ProductDeletionSchedulePayload(Guid ProductId, Guid Generation);
public sealed class ProductDeletionScheduleHandler(HawalekDbContext context, IStoreContentMaintenance stores, PayloadProtection protection, IBackgroundJobClient jobs) : IOutboxHandler
{
    public const string KindName = "Catalog.ScheduleProductPurge.v1";
    public string Kind => KindName;
    public async Task<OutboxHandlingResult> HandleAsync(Guid messageId, string protectedPayload, CancellationToken cancellationToken)
    {
        var payload = protection.Unprotect<ProductDeletionSchedulePayload>(Kind, protectedPayload);
        var storeId = await context.Set<Product>().AsNoTracking().Where(value => value.Id == payload.ProductId).Select(value => (Guid?)value.StoreId).SingleOrDefaultAsync(cancellationToken);
        if (storeId is null) return OutboxHandlingResult.Suppressed;
        await using var transaction = await context.BeginAsync(cancellationToken);
        if (await stores.LockOwnerInsideTransactionAsync(storeId.Value, cancellationToken) is null) return OutboxHandlingResult.Suppressed;
        var product = await context.Set<Product>().SingleOrDefaultAsync(value => value.Id == payload.ProductId && value.StoreId == storeId.Value, cancellationToken);
        if (product is null) return OutboxHandlingResult.Suppressed;
        await context.Entry(product).ReloadAsync(cancellationToken);
        if (product.DeletedAt is null || product.DeletionGeneration != payload.Generation) return OutboxHandlingResult.Suppressed;
        if (product.ScheduledPurgeJobId is null)
        {
            // Hangfire and application SQL commit separately. Duplicate jobs after a lost acknowledgement
            // are harmless: the current deletion generation and deadline guard the actual purge.
            var jobId = jobs.Schedule<ProductPurgeJob>(job => job.RunAsync(payload.ProductId, payload.Generation, CancellationToken.None), product.PurgeAt!.Value);
            product.RecordPurgeSchedule(jobId); await context.SaveChangesAsync(cancellationToken);
        }
        await transaction.CommitAsync(cancellationToken); return OutboxHandlingResult.Completed;
    }
}

public sealed class ProductPurgeJob(HawalekDbContext context, IStoreContentMaintenance stores, StoredImageDeletionIntents files, TimeProvider clock)
{
    [Queue("storage"), AutomaticRetry(Attempts = 10)]
    public async Task RunAsync(Guid productId, Guid generation, CancellationToken cancellationToken)
    {
        try
        {
            var storeId = await context.Set<Product>().AsNoTracking().Where(value => value.Id == productId).Select(value => (Guid?)value.StoreId).SingleOrDefaultAsync(cancellationToken);
            if (storeId is null) return;
            await using var transaction = await context.BeginAsync(cancellationToken);
            var ownerId = await stores.LockOwnerInsideTransactionAsync(storeId.Value, cancellationToken);
            if (ownerId is null) return;
            var product = await context.Set<Product>().Include(value => value.Images).SingleOrDefaultAsync(value => value.Id == productId && value.StoreId == storeId.Value, cancellationToken);
            if (product is null) return;
            await context.Entry(product).ReloadAsync(cancellationToken);
            var now = clock.GetUtcNow();
            if (!product.CanPurge(generation, now)) return;
            foreach (var key in product.Images.SelectMany(value => new[] { value.DisplayKey, value.ThumbnailKey }).Distinct(StringComparer.Ordinal)) files.Add(key, ownerId.Value);
            context.Add(AuditEntry.Record(product.DeletedBy!.Value, "Product.Purge", "Product", productId, null, now, "Trash", "Purged"));
            context.Remove(product); await context.SaveChangesAsync(cancellationToken); await transaction.CommitAsync(cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch (Exception) { throw new InvalidOperationException("Product purge failed."); }
    }
}
