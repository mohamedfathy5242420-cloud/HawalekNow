using System.Data.Common;
using System.Diagnostics;
using HawalekNow.Application.Modules.Catalog.Abstractions;
using HawalekNow.Application.Modules.Locations;
using HawalekNow.Application.Shared.Caching;
using HawalekNow.Domain.Modules.Catalog;
using Activity = HawalekNow.Domain.Modules.Catalog.Activity;
using HawalekNow.Domain.Modules.Locations;
using HawalekNow.Infrastructure.Modules.Catalog;
using HawalekNow.Infrastructure.Modules.Locations;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.IntegrationTests.Fixtures.ReferenceSeed;

internal sealed class FailAreaInsert : DbCommandInterceptor
{
    public bool Fired { get; private set; }

    private void Check(DbCommand command)
    {
        if (command.CommandText.Contains("INSERT INTO [locations].[Areas]", StringComparison.Ordinal) || command.CommandText.Contains("MERGE [locations].[Areas]", StringComparison.Ordinal))
        {
            Fired = true;
            throw new InvalidOperationException("Test-only partial seed failure.");
        }
    }

    public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result, CancellationToken cancellationToken = default)
    {
        Check(command);
        return base.ReaderExecutingAsync(command, eventData, result, cancellationToken);
    }

    public override ValueTask<InterceptionResult<int>> NonQueryExecutingAsync(DbCommand command, CommandEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        Check(command);
        return base.NonQueryExecutingAsync(command, eventData, result, cancellationToken);
    }
}
