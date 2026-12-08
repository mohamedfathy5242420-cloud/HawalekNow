using Microsoft.Data.SqlClient;

namespace HawalekNow.IntegrationTests;

public sealed record SearchCommandCapture(string Sql, SqlParameter[] Parameters);
