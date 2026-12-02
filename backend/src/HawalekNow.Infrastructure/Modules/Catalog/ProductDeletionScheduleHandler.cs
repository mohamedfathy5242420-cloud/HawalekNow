using Hangfire;
using HawalekNow.Application.Modules.Merchants.Contracts;
using HawalekNow.Application.Shared.Messaging;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Infrastructure.Shared.Messaging;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Modules.Catalog;

public sealed class ProductDeletionScheduleHandler(
    HawalekDbContext context,
    IStoreContentMaintenance stores,
    PayloadProtection protection,
    IBackgroundJobClient jobs)
    : IOutboxHandler
{
    public const string KindName = "Catalog.ScheduleProductPurge.v1";
    public string Kind => KindName;

    public async Task<OutboxHandlingResult> HandleAsync(
        Guid messageId,
        string protectedPayload,
        CancellationToken cancellationToken)
    {
        var payload = protection.Unprotect<ProductDeletionSchedulePayload>(Kind, protectedPayload);
        var storeId = await context.Set<Product>().AsNoTracking().Where(value => value.Id == payload.ProductId).Select(value => (Guid?)value.StoreId).SingleOrDefaultAsync(cancellationToken);
        if (storeId is null)
            return OutboxHandlingResult.Suppressed;
        await using var transaction = await context.BeginAsync(cancellationToken);
        if (await stores.LockOwnerInsideTransactionAsync(storeId.Value, cancellationToken) is null)
            return OutboxHandlingResult.Suppressed;
        var product = await context.Set<Product>().SingleOrDefaultAsync(
            value => value.Id == payload.ProductId
            && value.StoreId == storeId.Value,
            cancellationToken);
        if (product is null)
            return OutboxHandlingResult.Suppressed;
        await context.Entry(product).ReloadAsync(cancellationToken);
        if (product.DeletedAt is null || product.DeletionGeneration != payload.Generation)
            return OutboxHandlingResult.Suppressed;
        if (product.ScheduledPurgeJobId is null)
        {
            // Hangfire and application SQL commit separately. Duplicate jobs after a lost acknowledgement
            // are harmless: the current deletion generation and deadline guard the actual purge.
            var jobId = jobs.Schedule<ProductPurgeJob>(
                job => job.RunAsync(
                    payload.ProductId,
                    payload.Generation,
                    CancellationToken.None),
                product.PurgeAt!.Value);
            product.RecordPurgeSchedule(jobId);
            await context.SaveChangesAsync(cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
        return OutboxHandlingResult.Completed;
    }
}
