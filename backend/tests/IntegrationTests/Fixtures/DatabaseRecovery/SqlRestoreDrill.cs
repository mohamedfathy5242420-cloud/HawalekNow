using System.Text.RegularExpressions;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.IntegrationTests.Fixtures.DatabaseRecovery;

public sealed class SqlRestoreDrill : IAsyncDisposable
{
    private readonly string master;
    private readonly string sourceName;
    private readonly string targetName = "HN_P09_Restore_" + Guid.NewGuid().ToString("N");
    private bool restoreAttempted;
    public string ConnectionString { get; }
    public string BackupPath { get; }

    public SqlRestoreDrill(SqlDatabase source)
    {
        var sourceBuilder = new SqlConnectionStringBuilder(source.ConnectionString);
        var configured = Environment.GetEnvironmentVariable("HAWALEKNOW_TEST_SQL")
            ?? throw new InvalidOperationException("Recovery requires the isolated test SQL server.");
        var masterBuilder = new SqlConnectionStringBuilder(configured);
        sourceName = sourceBuilder.InitialCatalog;
        if (masterBuilder.InitialCatalog != "master" || masterBuilder.DataSource != sourceBuilder.DataSource ||
            !Regex.IsMatch(sourceName, "^HN_P02_Test_[a-f0-9]{32}$"))
            throw new InvalidOperationException("Recovery is restricted to the newly created fixture database on the configured test server.");
        master = masterBuilder.ConnectionString;
        sourceBuilder.InitialCatalog = targetName;
        ConnectionString = sourceBuilder.ConnectionString;
        BackupPath = "/var/opt/mssql/data/" + targetName + ".bak";
    }

    public HawalekDbContext CreateContext() => new(new DbContextOptionsBuilder<HawalekDbContext>()
        .UseSqlServer(ConnectionString, sql => sql.UseNetTopologySuite().MigrationsHistoryTable("__EFMigrationsHistory", "operations")).Options);

    public async Task BackupAndRestoreAsync()
    {
        await using var connection = new SqlConnection(master);
        await connection.OpenAsync();
        await using (var absent = connection.CreateCommand())
        {
            absent.CommandText = "SELECT COUNT(*) FROM sys.databases WHERE name=@target";
            absent.Parameters.AddWithValue("@target", targetName);
            Assert.Equal(0, (int)(await absent.ExecuteScalarAsync())!);
        }
        var files = new List<(string Name, int Type)>();
        await using (var query = connection.CreateCommand())
        {
            query.CommandText = $"SELECT name,CAST(type AS int),physical_name FROM [{sourceName}].sys.database_files ORDER BY file_id";
            await using var reader = await query.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                if (!reader.GetString(2).StartsWith("/var/opt/mssql/data/", StringComparison.Ordinal))
                    throw new InvalidOperationException("This drill requires the isolated Linux SQL container data directory.");
                files.Add((reader.GetString(0), reader.GetInt32(1)));
            }
        }
        Assert.Equal(new[] { 0, 1 }, files.Select(value => value.Type).ToArray());
        await using (var backup = connection.CreateCommand())
        {
            backup.CommandTimeout = 120;
            backup.CommandText = $"BACKUP DATABASE [{sourceName}] TO DISK=@backup WITH COPY_ONLY, INIT, CHECKSUM";
            backup.Parameters.AddWithValue("@backup", BackupPath);
            await backup.ExecuteNonQueryAsync();
        }
        await using (var verify = connection.CreateCommand())
        {
            verify.CommandTimeout = 120;
            verify.CommandText = "RESTORE VERIFYONLY FROM DISK=@backup WITH CHECKSUM";
            verify.Parameters.AddWithValue("@backup", BackupPath);
            await verify.ExecuteNonQueryAsync();
        }
        await using (var restore = connection.CreateCommand())
        {
            restore.CommandTimeout = 120;
            restore.CommandText = $"RESTORE DATABASE [{targetName}] FROM DISK=@backup WITH MOVE @dataName TO @dataPath, MOVE @logName TO @logPath, RECOVERY, CHECKSUM";
            restore.Parameters.AddWithValue("@backup", BackupPath);
            restore.Parameters.AddWithValue("@dataName", files[0].Name);
            restore.Parameters.AddWithValue("@dataPath", "/var/opt/mssql/data/" + targetName + ".mdf");
            restore.Parameters.AddWithValue("@logName", files[1].Name);
            restore.Parameters.AddWithValue("@logPath", "/var/opt/mssql/data/" + targetName + "_log.ldf");
            restoreAttempted = true;
            await restore.ExecuteNonQueryAsync();
        }
        await using var integrity = connection.CreateCommand();
        integrity.CommandTimeout = 120;
        integrity.CommandText = $"DBCC CHECKDB ([{targetName}]) WITH NO_INFOMSGS, ALL_ERRORMSGS";
        await integrity.ExecuteNonQueryAsync();
    }

    public static async Task<SortedDictionary<string, long>> TableCountsAsync(string connectionString)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();
        var tables = new List<(string Schema, string Name)>();
        await using (var listing = connection.CreateCommand())
        {
            listing.CommandText = "SELECT s.name,t.name FROM sys.tables t JOIN sys.schemas s ON s.schema_id=t.schema_id WHERE t.is_ms_shipped=0 ORDER BY s.name,t.name";
            await using var reader = await listing.ExecuteReaderAsync();
            while (await reader.ReadAsync())
                tables.Add((reader.GetString(0), reader.GetString(1)));
        }
        var result = new SortedDictionary<string, long>(StringComparer.Ordinal);
        foreach (var table in tables)
        {
            if (!Regex.IsMatch(table.Schema, "^[A-Za-z_][A-Za-z0-9_]*$") || !Regex.IsMatch(table.Name, "^[A-Za-z_][A-Za-z0-9_]*$"))
                throw new InvalidOperationException("Unexpected table identifier in the controlled test schema.");
            await using var count = connection.CreateCommand();
            count.CommandText = $"SELECT COUNT_BIG(*) FROM [{table.Schema}].[{table.Name}]";
            result.Add(table.Schema + "." + table.Name, (long)(await count.ExecuteScalarAsync())!);
        }
        return result;
    }

    public async ValueTask DisposeAsync()
    {
        if (!restoreAttempted)
            return;
        if (!Regex.IsMatch(targetName, "^HN_P09_Restore_[a-f0-9]{32}$") || targetName == sourceName)
            throw new InvalidOperationException("Refusing cleanup of an unowned restored database.");
        SqlConnection.ClearPool(new SqlConnection(ConnectionString));
        await using var connection = new SqlConnection(master);
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = $"IF DB_ID(@target) IS NOT NULL BEGIN ALTER DATABASE [{targetName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [{targetName}]; END";
        command.Parameters.AddWithValue("@target", targetName);
        await command.ExecuteNonQueryAsync();
        // The .bak is retained inside this run's isolated, labelled SQL container until its owned cleanup.
    }
}
