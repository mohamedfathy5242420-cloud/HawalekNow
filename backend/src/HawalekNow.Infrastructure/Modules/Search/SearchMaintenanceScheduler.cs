using Hangfire;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.Infrastructure.Modules.Search;

public sealed class SearchMaintenanceScheduler(IServiceProvider provider, IConfiguration configuration) : IHostedService
{
    public Task StartAsync(CancellationToken cancellationToken)
    {
        if (!configuration.GetValue("Background:Enabled", true))
            return Task.CompletedTask;
        var recurring = provider.GetRequiredService<IRecurringJobManager>();
        var jobs = provider.GetRequiredService<IBackgroundJobClient>();
        recurring.AddOrUpdate<SearchProjection>("search-reconcile-v1", job => job.RefreshAsync(CancellationToken.None), "*/5 * * * *", new RecurringJobOptions { TimeZone = TimeZoneInfo.Utc });
        jobs.Enqueue<SearchProjection>(job => job.RefreshAsync(CancellationToken.None));
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
