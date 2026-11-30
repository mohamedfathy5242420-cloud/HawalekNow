using HawalekNow.Application.Shared.Messaging;
using HawalekNow.Application.Shared.Storage;
using HawalekNow.Infrastructure.Shared.Messaging;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.Infrastructure.Shared.Storage;

public sealed class StoredImageCleanup(HawalekDbContext context, IFileStorage files, StoredFileLock fileLock,
    IEnumerable<IStoredImageReferences> references)
{
    public async Task<bool> DeleteUnreferencedAsync(string key, CancellationToken cancellationToken)
    {
        if (!ImageStorageLimits.ValidKey(key)) throw new InvalidImageException();
        var owners = references.ToArray();
        if (owners.Length == 0) throw new InvalidOperationException("Image reference owners must be registered before cleanup.");
        await using var transaction = await context.BeginAsync(cancellationToken);
        await fileLock.AcquireAsync(key, cancellationToken);
        foreach (var owner in owners)
            if (await owner.ContainsAsync(key, cancellationToken)) return false;
        await files.DeleteOwnedAsync(key, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return true;
    }

    // Must run after disposal of the mutation transaction, even when Commit acknowledgement was lost.
    // The lock waits for that transaction's outcome; fresh SQL queries, never tracked entities, decide deletion.
    public async Task TryCompensateAsync(string? key)
    {
        if (key is null) return;
        try { context.ChangeTracker.Clear(); await DeleteUnreferencedAsync(key, CancellationToken.None); }
        catch (Exception) { /* Uncertain SQL/storage state retains the file for the existing reconciliation job. */ }
    }
}

public sealed record StoredImageDeletePayload(string Key);
public sealed class StoredImageDeletionIntents(OutboxWriter writer, PayloadProtection protection)
{
    public void Add(string key, Guid actorId)
    {
        if (!ImageStorageLimits.ValidKey(key)) throw new InvalidOperationException("A generated image key is required.");
        writer.Add(StoredImageDeleteHandler.KindName,
            protection.Protect(StoredImageDeleteHandler.KindName, new StoredImageDeletePayload(key)), actorId);
    }
}

public sealed class StoredImageDeleteHandler(IServiceProvider services, PayloadProtection protection) : IOutboxHandler
{
    public const string KindName = "Storage.DeleteImage.v1";
    public string Kind => KindName;
    public async Task<OutboxHandlingResult> HandleAsync(Guid messageId, string protectedPayload, CancellationToken cancellationToken)
    {
        var payload = protection.Unprotect<StoredImageDeletePayload>(Kind, protectedPayload);
        // Resolving file storage eagerly would also break unrelated OTP delivery when its volume is unavailable.
        return await services.GetRequiredService<StoredImageCleanup>().DeleteUnreferencedAsync(payload.Key, cancellationToken)
            ? OutboxHandlingResult.Completed : OutboxHandlingResult.Suppressed;
    }
}
