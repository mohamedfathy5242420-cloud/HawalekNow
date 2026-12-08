using System.Data.Common;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace HawalekNow.IntegrationTests;

public sealed class SearchSqlRecorder : DbCommandInterceptor
{
    public SearchCommandCapture? LastPage { get; private set; }
    public SearchCommandCapture? LastScope { get; private set; }

    public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
        DbCommand command,
        CommandEventData eventData,
        InterceptionResult<DbDataReader> result,
        CancellationToken cancellationToken = default)
    {
        if (command.CommandText.Contains("CONTAINSTABLE", StringComparison.Ordinal) && command.CommandText.Contains("OFFSET", StringComparison.Ordinal))
        {
            LastPage = new(command.CommandText, command.Parameters.Cast<SqlParameter>()
                .Select(value => (SqlParameter)((ICloneable)value).Clone()).ToArray());
        }
        else if (command.CommandText.Contains("STDistance", StringComparison.Ordinal))
        {
            LastScope = new(command.CommandText, command.Parameters.Cast<SqlParameter>()
                .Select(value => (SqlParameter)((ICloneable)value).Clone()).ToArray());
        }
        return ValueTask.FromResult(result);
    }
}
