using Hangfire.SqlServer;
using HawalekNow.Application.Shared.Operations;
using HawalekNow.Application.Shared.Operations.Models;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace HawalekNow.Infrastructure.Shared.Operations;

public sealed class JobOperations(HawalekDbContext context, IConfiguration configuration) : IJobOperations
{
    public async Task<JobOperationalCounts> CountsAsync(CancellationToken cancellationToken)
    {
        var initialized = await context.Database.SqlQueryRaw<int>("""
            SELECT CASE WHEN OBJECT_ID(N'hangfire.Job', N'U') IS NULL THEN 0 ELSE 1 END AS [Value]
            """).SingleAsync(cancellationToken);
        if (initialized == 0)
            return new(false);
        cancellationToken.ThrowIfCancellationRequested();
        // A read endpoint never prepares or upgrades Hangfire's schema, even when the worker is disabled.
        var storage = new SqlServerStorage(configuration.GetConnectionString("Application")
            ?? throw new InvalidOperationException("Configure the application database."),
            new SqlServerStorageOptions { SchemaName = "hangfire", PrepareSchemaIfNecessary = false, TryAutoDetectSchemaDependentOptions = false });
        var counts = storage.GetMonitoringApi().GetStatistics();
        cancellationToken.ThrowIfCancellationRequested();
        return new(true, counts.Enqueued, counts.Processing, counts.Failed, counts.Scheduled, counts.Succeeded, counts.Servers);
    }
}
