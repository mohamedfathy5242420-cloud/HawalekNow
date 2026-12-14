using Hangfire;
using Hangfire.AspNetCore;
using Hangfire.Logging;
using Hangfire.SqlServer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace HawalekNow.Infrastructure.Shared.Messaging;

public static class BackgroundRegistration
{
    public static IServiceCollection AddOutboxPersistence(this IServiceCollection services)
    {
        services.TryAddSingleton<PayloadProtection>();
        services.TryAddScoped<OutboxWriter>();
        services.TryAddScoped<HawalekNow.Application.Shared.Messaging.IOutboxRecovery>(provider => new OutboxRecovery(
            provider.GetRequiredService<HawalekNow.Infrastructure.Shared.Persistence.HawalekDbContext>(),
            kind => provider.GetServices<OutboxHandlerRegistration>().SingleOrDefault(value => value.Kind == kind && value.SupportsRecovery)?.Resolve(provider),
            provider.GetRequiredService<TimeProvider>()));
        services.TryAddScoped<HawalekNow.Application.Shared.Operations.IOutboxOperations, HawalekNow.Infrastructure.Shared.Operations.OutboxOperations>();
        services.TryAddScoped<HawalekNow.Application.Shared.Operations.IJobOperations, HawalekNow.Infrastructure.Shared.Operations.JobOperations>();
        services.TryAddEnumerable(ServiceDescriptor.Singleton<HawalekNow.Infrastructure.Shared.Auditing.IAuditChangeSource, HawalekNow.Infrastructure.Shared.Operations.OutboxAuditChanges>());
        return services;
    }

    public static IServiceCollection AddOutboxHandler<T>(this IServiceCollection services, string kind, bool supportsRecovery = false)
        where T : class, HawalekNow.Application.Shared.Messaging.IOutboxHandler => services
        .AddScoped<T>()
        .AddScoped<HawalekNow.Application.Shared.Messaging.IOutboxHandler>(provider => provider.GetRequiredService<T>())
        .AddSingleton(new OutboxHandlerRegistration(kind, provider => provider.GetRequiredService<T>(), supportsRecovery));

    public static IServiceCollection AddBackgroundProcessing(this IServiceCollection services)
    {
        // Deliberately closed: no global Serilog logger or general Hangfire/SQL diagnostics can expose metadata.
        LogProvider.SetCurrentLogProvider(new ClosedHangfireLogs());
        services.AddOutboxPersistence();
        services.AddScoped<OutboxPump>();
        services.AddSingleton<JobStorage>(provider => new SqlServerStorage(provider.GetRequiredService<IConfiguration>().GetConnectionString("Application") ?? throw new InvalidOperationException("Configure the application database."), new SqlServerStorageOptions { SchemaName = "hangfire", PrepareSchemaIfNecessary = true, QueuePollInterval = TimeSpan.FromSeconds(1), SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5), UseRecommendedIsolationLevel = true }));
        services.AddSingleton<IBackgroundJobClient>(provider => new BackgroundJobClient(provider.GetRequiredService<JobStorage>()));
        services.AddSingleton<IRecurringJobManager>(provider => new RecurringJobManager(provider.GetRequiredService<JobStorage>()));
        services.AddHostedService<HangfireWorker>();
        return services;
    }

    private sealed class ClosedHangfireLogs : ILogProvider, ILog
    {
        public ILog GetLogger(string name) => this;
        public bool Log(LogLevel logLevel, Func<string> messageFunc, Exception? exception = null) => false;
    }
}

public sealed class HangfireWorker(IServiceProvider provider, IConfiguration configuration) : IHostedService, IDisposable
{
    private BackgroundJobServer? server;
    public Task StartAsync(CancellationToken cancellationToken)
    {
        if (!configuration.GetValue("Background:Enabled", true))
            return Task.CompletedTask;
        var storage = provider.GetRequiredService<JobStorage>();
        server = new BackgroundJobServer(new BackgroundJobServerOptions { WorkerCount = 1, Queues = ["identity", "storage", "search"], SchedulePollingInterval = TimeSpan.FromSeconds(1), StopTimeout = TimeSpan.FromSeconds(5), ShutdownTimeout = TimeSpan.FromSeconds(10), Activator = new AspNetCoreJobActivator(provider.GetRequiredService<IServiceScopeFactory>()) }, storage);
        provider.GetRequiredService<IRecurringJobManager>().AddOrUpdate<OutboxPump>("outbox-v1", job => job.RunAsync(CancellationToken.None), Cron.Minutely(), new RecurringJobOptions { TimeZone = TimeZoneInfo.Utc });
        provider.GetRequiredService<IBackgroundJobClient>().Enqueue<OutboxPump>(job => job.RunAsync(CancellationToken.None));
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        var owned = Interlocked.Exchange(ref server, null);
        owned?.SendStop();
        owned?.Dispose();
        return Task.CompletedTask;
    }

    public void Dispose() => Interlocked.Exchange(ref server, null)?.Dispose();
}
