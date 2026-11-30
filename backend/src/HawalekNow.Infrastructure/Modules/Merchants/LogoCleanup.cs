using Hangfire;
using HawalekNow.Application.Shared.Messaging;
using HawalekNow.Application.Shared.Storage;
using HawalekNow.Infrastructure.Shared.Messaging;
using HawalekNow.Infrastructure.Shared.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace HawalekNow.Infrastructure.Modules.Merchants;

public sealed record LogoDeletePayload(string Key);
public sealed class LogoDeletionIntents(OutboxWriter writer, PayloadProtection protection)
{
    public void Add(string key, Guid ownerId)
    {
        if (!ImageStorageLimits.ValidKey(key)) throw new InvalidOperationException("A generated image key is required.");
        writer.Add(LogoDeleteHandler.KindName, protection.Protect(LogoDeleteHandler.KindName, new LogoDeletePayload(key)), ownerId);
    }
}

// Persisted job names and legacy outbox payloads remain compatible; all deletion now uses every module's references.
public sealed class LogoCleanup(StoredImageCleanup cleanup)
{
    public Task<bool> DeleteUnreferencedAsync(string key, CancellationToken cancellationToken) => cleanup.DeleteUnreferencedAsync(key, cancellationToken);
    public Task TryCompensateAsync(string? key) => cleanup.TryCompensateAsync(key);
}

public sealed class LogoDeleteHandler(IServiceProvider services, PayloadProtection protection) : IOutboxHandler
{
    public const string KindName = "Merchants.DeleteLogo.v1";
    public string Kind => KindName;
    public async Task<OutboxHandlingResult> HandleAsync(Guid messageId, string protectedPayload, CancellationToken cancellationToken)
    {
        var payload = protection.Unprotect<LogoDeletePayload>(Kind, protectedPayload);
        // Resolve storage only for this message kind; a storage failure must not prevent OTP dispatch.
        var deleted = await services.GetRequiredService<LogoCleanup>().DeleteUnreferencedAsync(payload.Key, cancellationToken);
        return deleted ? OutboxHandlingResult.Completed : OutboxHandlingResult.Suppressed;
    }
}

public sealed class LogoReconciliationJob(IFileStorage files, LogoCleanup cleanup, TimeProvider clock)
{
    [Queue("storage"), AutomaticRetry(Attempts = 3)]
    public async Task<int> RunAsync(CancellationToken cancellationToken)
    {
        var deleted = 0;
        await foreach (var image in files.OldImagesAsync(clock.GetUtcNow().AddHours(-24), cancellationToken))
        {
            try { if (await cleanup.DeleteUnreferencedAsync(image.Key, cancellationToken)) deleted++; }
            catch (IOException) { /* Retain changed/unavailable files. Ownership must never be guessed. */ }
            catch (UnauthorizedAccessException) { }
        }
        return deleted;
    }
}

public sealed class MerchantMaintenanceScheduler(IServiceProvider services, IConfiguration configuration) : IHostedService
{
    public Task StartAsync(CancellationToken cancellationToken)
    {
        if (configuration.GetValue("Background:Enabled", true))
            services.GetRequiredService<IRecurringJobManager>().AddOrUpdate<LogoReconciliationJob>("merchant-logo-reconciliation-v1",
                job => job.RunAsync(CancellationToken.None), Cron.Hourly(), new RecurringJobOptions { TimeZone = TimeZoneInfo.Utc });
        return Task.CompletedTask;
    }
    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
