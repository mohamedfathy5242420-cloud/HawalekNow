using HawalekNow.Application.Shared.Messaging;
using HawalekNow.Infrastructure.Shared.Messaging;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.Infrastructure.Modules.Merchants;

public sealed class LogoDeleteHandler(IServiceProvider services, PayloadProtection protection) : IOutboxHandler
{
    public const string KindName = "Merchants.DeleteLogo.v1";
    public string Kind => KindName;

    public async Task<OutboxHandlingResult> HandleAsync(
        Guid messageId,
        string protectedPayload,
        CancellationToken cancellationToken)
    {
        var payload = protection.Unprotect<LogoDeletePayload>(Kind, protectedPayload);
        // Resolve storage only for this message kind; a storage failure must not prevent OTP dispatch.
        var deleted = await services.GetRequiredService<LogoCleanup>().DeleteUnreferencedAsync(
            payload.Key,
            cancellationToken);
        return deleted ? OutboxHandlingResult.Completed : OutboxHandlingResult.Suppressed;
    }
}
