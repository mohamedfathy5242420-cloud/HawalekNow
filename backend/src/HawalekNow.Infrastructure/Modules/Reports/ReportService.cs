using HawalekNow.Application.Modules.Catalog.Contracts;
using HawalekNow.Application.Modules.Identity.Contracts;
using HawalekNow.Application.Modules.Merchants.Contracts;
using HawalekNow.Application.Modules.Reports.Abstractions;
using HawalekNow.Application.Modules.Reports.Models;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Application.Shared.Storage;
using HawalekNow.Domain.Modules.Reports;
using HawalekNow.Infrastructure.Shared.Persistence;
using HawalekNow.Infrastructure.Shared.Storage;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Modules.Reports;

public sealed class ReportService(HawalekDbContext context, IAccountAccess accounts, IProductInteractions products,
    IStoreInteractions stores, IFileStorage files, StoredFileLock fileLock, StoredImageCleanup cleanup, TimeProvider clock) : IReportService
{
    public Task<Result<ReportReceipt>> CreatePickupPointAsync(Guid actorId, Guid targetId, string reason,
        string? note, Stream? image, CancellationToken cancellationToken) =>
        CreateAsync(actorId, targetId, reason, note, image, ReportTargetKind.PickupPoint, cancellationToken);

    public Task<Result<ReportReceipt>> CreateProductAsync(Guid actorId, Guid targetId, string reason,
        string? note, Stream? image, CancellationToken cancellationToken) =>
        CreateAsync(actorId, targetId, reason, note, image, ReportTargetKind.Product, cancellationToken);

    private async Task<Result<ReportReceipt>> CreateAsync(Guid actorId, Guid targetId, string reason,
        string? note, Stream? image, ReportTargetKind kind, CancellationToken cancellationToken)
    {
        if (actorId == Guid.Empty || targetId == Guid.Empty || !ReportReasonRules.Valid(kind, reason) ||
            !ReportReasonRules.Note(note) || image is not null && !image.CanRead)
            return Fail(ErrorKind.Validation);
        string? key = image is null ? null : Guid.CreateVersion7().ToString("N");
        var attemptedWrite = false;
        var committed = false;
        try
        {
            await using var transaction = await context.BeginAsync(cancellationToken);
            if (await accounts.FindForMutationAsync(actorId, cancellationToken) is not
                { AccountType: "Customer", EmailConfirmed: true, IsActive: true })
                return Fail(ErrorKind.Forbidden);
            var target = await TargetAsync(targetId, kind, cancellationToken);
            if (target is null)
                return Fail(ErrorKind.NotFound);
            if (key is not null)
            {
                await fileLock.AcquireAsync(key, cancellationToken);
                attemptedWrite = true;
                await files.WriteImageAsync(key, image!, cancellationToken);
            }
            var report = Report.Create(actorId, targetId, target.Value.StoreId, target.Value.OwnerId,
                reason, note, key, clock.GetUtcNow(), kind);
            context.Add(report);
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            committed = true;
            return Result<ReportReceipt>.Success(Receipt(report));
        }
        catch (InvalidImageException)
        {
            context.ChangeTracker.Clear();
            return Fail(ErrorKind.Validation);
        }
        catch (DbUpdateException)
        {
            context.ChangeTracker.Clear();
            return Fail(ErrorKind.Conflict);
        }
        catch (SqlException error) when (error.Number is 1205 or 1222 or 51003 or 51021)
        {
            context.ChangeTracker.Clear();
            return Fail(ErrorKind.Conflict);
        }
        catch (IOException)
        {
            context.ChangeTracker.Clear();
            return Fail(ErrorKind.Unavailable);
        }
        catch (UnauthorizedAccessException)
        {
            context.ChangeTracker.Clear();
            return Fail(ErrorKind.Unavailable);
        }
        finally
        {
            // Dispose/rollback precedes this fresh reference check, including an ambiguous Commit acknowledgement.
            if (attemptedWrite && !committed)
                await cleanup.TryCompensateAsync(key);
        }
    }

    private async Task<(Guid StoreId, Guid OwnerId)?> TargetAsync(Guid targetId, ReportTargetKind kind, CancellationToken cancellationToken)
    {
        if (kind == ReportTargetKind.PickupPoint)
        {
            var pickupStore = await stores.PublicPickupPointStoreAsync(targetId, cancellationToken);
            return pickupStore is null ? null : (pickupStore.StoreId, pickupStore.OwnerUserId);
        }
        if (kind != ReportTargetKind.Product)
            return null;
        var product = await products.PublicAsync(targetId, cancellationToken);
        if (product is null)
            return null;
        var store = await stores.PublicAsync(product.StoreId, cancellationToken);
        return store is null ? null : (store.StoreId, store.OwnerUserId);
    }

    internal static ReportReceipt Receipt(Report value) => new(value.Id, value.Kind.ToString(), value.TargetId,
        value.Status.ToString(), value.CreatedAt, value.ImageKey is not null);
    private static Result<ReportReceipt> Fail(ErrorKind kind) => Result<ReportReceipt>.Failure(new(kind));
}
