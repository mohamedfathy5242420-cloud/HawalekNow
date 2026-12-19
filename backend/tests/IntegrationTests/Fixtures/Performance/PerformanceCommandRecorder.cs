using System.Collections.Concurrent;
using System.Data.Common;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace HawalekNow.IntegrationTests.Fixtures.Performance;

public sealed class PerformanceCommandRecorder(string database) : DbCommandInterceptor
{
    private readonly ConcurrentDictionary<string, ConcurrentDictionary<string, byte>> commands = new(StringComparer.Ordinal);
    public string? Workload { get; set; }
    public IReadOnlyDictionary<string, string[]> Snapshot() => commands.ToDictionary(pair => pair.Key, pair => pair.Value.Keys.ToArray());

    private void Capture(DbCommand command)
    {
        var workload = Workload;
        if (workload is not null && command.Connection?.Database == database &&
            command.CommandText.TrimStart().StartsWith("SELECT", StringComparison.OrdinalIgnoreCase))
            commands.GetOrAdd(command.CommandText, _ => new(StringComparer.Ordinal)).TryAdd(workload, 0);
        // Parameter values, connection strings and responses are deliberately never collected.
    }

    public override InterceptionResult<DbDataReader> ReaderExecuting(DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result)
    {
        Capture(command);
        return result;
    }

    public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(DbCommand command, CommandEventData eventData,
        InterceptionResult<DbDataReader> result, CancellationToken cancellationToken = default)
    {
        Capture(command);
        return ValueTask.FromResult(result);
    }
}
