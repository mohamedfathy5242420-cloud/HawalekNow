using System.Data.Common;
using HawalekNow.Infrastructure.Modules.Catalog;
using HawalekNow.Infrastructure.Modules.Locations;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace HawalekNow.IntegrationTests.Fixtures.ReferenceLockTimeout;

internal sealed class Capture : DbCommandInterceptor
{
    public int? Seconds { get; set; }

    public override ValueTask<InterceptionResult<int>> NonQueryExecutingAsync(DbCommand command, CommandEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        if (command.CommandText.Contains("sp_getapplock", StringComparison.Ordinal))
            Seconds = command.CommandTimeout;
        return base.NonQueryExecutingAsync(command, eventData, result, cancellationToken);
    }
}
