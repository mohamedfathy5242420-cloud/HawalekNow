using HawalekNow.Application.Shared.Messaging;
using HawalekNow.Infrastructure.Shared.Messaging;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.Infrastructure.Shared.Storage;

public sealed class StoredImageDeleteHandler(IServiceProvider services, PayloadProtection protection) : IOutboxHandler
{
    public const string KindName = "Storage.DeleteImage.v1";
    public string Kind => KindName;

    public async Task<OutboxHandlingResult> HandleAsync(
        Guid messageId,
        string protectedPayload,
        CancellationToken cancellationToken)
    {
        var payload = protection.Unprotect<StoredImageDeletePayload>(Kind, protectedPayload);
        // Resolving file storage eagerly would also break unrelated OTP delivery when its volume is unavailable.
        return await services.GetRequiredService<StoredImageCleanup>().DeleteUnreferencedAsync(
            payload.Key,
            cancellationToken) ? OutboxHandlingResult.Completed : OutboxHandlingResult.Suppressed;
    }
}
