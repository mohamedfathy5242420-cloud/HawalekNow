using System.Data.Common;
using HawalekNow.Application.Modules.Search;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Domain.Modules.Search;
using HawalekNow.Infrastructure.Modules.Search;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace HawalekNow.IntegrationTests.Fixtures.SynonymPersistence;

internal sealed class FailTerms : DbCommandInterceptor
{
    public bool Fired { get; private set; }

    public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result, CancellationToken cancellationToken = default)
    {
        if (command.CommandText.Contains("INSERT INTO [search].[SynonymTerms]", StringComparison.Ordinal) || command.CommandText.Contains("MERGE [search].[SynonymTerms]", StringComparison.Ordinal))
        {
            Fired = true;
            throw new InvalidOperationException("Test-only replacement failure.");
        }

        return base.ReaderExecutingAsync(command, eventData, result, cancellationToken);
    }
}
