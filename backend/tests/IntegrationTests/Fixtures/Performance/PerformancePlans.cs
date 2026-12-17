using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Xml.Linq;
using Microsoft.Data.SqlClient;

namespace HawalekNow.IntegrationTests.Fixtures.Performance;

public static class PerformancePlans
{
    public static async Task<object[]> CaptureAsync(SqlDatabase database, PerformanceCommandRecorder recorder)
    {
        var captured = recorder.Snapshot();
        Assert.NotEmpty(captured);
        await using var connection = new SqlConnection(database.ConnectionString);
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT CONVERT(varchar(18),s.query_hash,1), t.text,
                   COALESCE(CONVERT(nvarchar(max),p.query_plan),CONVERT(nvarchar(max),c.query_plan)),
                   s.execution_count,s.last_logical_reads,s.last_rows,s.last_elapsed_time
            FROM sys.dm_exec_query_stats AS s
            CROSS APPLY sys.dm_exec_sql_text(s.sql_handle) AS t
            CROSS APPLY sys.dm_exec_plan_attributes(s.plan_handle) AS a
            OUTER APPLY sys.dm_exec_query_plan_stats(s.plan_handle) AS p
            OUTER APPLY sys.dm_exec_query_plan(s.plan_handle) AS c
            WHERE a.attribute=N'dbid' AND CONVERT(int,a.value)=DB_ID()
              AND COALESCE(p.query_plan,c.query_plan) IS NOT NULL
            ORDER BY s.last_execution_time DESC
            """;
        await using var reader = await command.ExecuteReaderAsync();
        var plans = new List<object>();
        var covered = new HashSet<string>(StringComparer.Ordinal);
        var shapes = new HashSet<string>(StringComparer.Ordinal);
        var seen = new HashSet<string>(StringComparer.Ordinal);
        while (await reader.ReadAsync())
        {
            var sql = reader.GetString(1);
            var matching = captured.Where(pair => sql.Contains(pair.Key, StringComparison.Ordinal) &&
                (pair.Key.Contains("[analytics].[Events]", StringComparison.Ordinal) ||
                 pair.Key.Contains("[catalog].[Products]", StringComparison.Ordinal) ||
                 pair.Key.Contains("[merchants].[Stores]", StringComparison.Ordinal))).ToArray();
            if (matching.Length == 0 || !seen.Add(reader.GetString(0)))
                continue;
            var workloads = matching.SelectMany(pair => pair.Value).Distinct().Order().ToArray();
            covered.UnionWith(workloads);
            foreach (var pair in matching)
            {
                if (pair.Key.Contains("[analytics].[Events]", StringComparison.Ordinal))
                    shapes.Add("Analytics aggregate");
                if (pair.Key.Contains("CONTAINSTABLE", StringComparison.OrdinalIgnoreCase) && pair.Key.Contains("[catalog].[Products]", StringComparison.Ordinal))
                    shapes.Add("Full-text product search");
                if (pair.Key.Contains("[catalog].[Products]", StringComparison.Ordinal) && !pair.Key.Contains("CONTAINSTABLE", StringComparison.OrdinalIgnoreCase))
                    shapes.Add("Product list");
                if (pair.Key.Contains("[merchants].[Stores]", StringComparison.Ordinal))
                    shapes.Add("Store query");
            }
            var xml = XDocument.Parse(reader.GetString(2));
            foreach (var attribute in xml.Descendants().Attributes().Where(attribute =>
                attribute.Name.LocalName is "ParameterCompiledValue" or "ParameterRuntimeValue").ToArray())
                attribute.Value = "[redacted test parameter]";
            var sanitized = xml.ToString(SaveOptions.DisableFormatting);
            var bytes = Encoding.UTF8.GetBytes(sanitized);
            using var compressed = new MemoryStream();
            using (var gzip = new GZipStream(compressed, CompressionLevel.SmallestSize, leaveOpen: true))
                gzip.Write(bytes);
            var actual = xml.Descendants().Any(element => element.Name.LocalName == "RunTimeCountersPerThread");
            var indexes = xml.Descendants().Attributes().Where(attribute => attribute.Name.LocalName == "Index")
                .Select(attribute => attribute.Value).Distinct().Order().ToArray();
            var operators = xml.Descendants().Attributes().Where(attribute => attribute.Name.LocalName == "PhysicalOp")
                .Select(attribute => attribute.Value).Distinct().Order().ToArray();
            var proof = new
            {
                queryHash = reader.GetString(0),
                workloads,
                sql = matching[0].Key,
                kind = actual ? "LastKnownActual" : "CachedEstimatedOrSimplified",
                executions = reader.GetInt64(3),
                lastLogicalReads = reader.GetInt64(4),
                lastReturnedRows = reader.GetInt64(5),
                lastElapsedMicroseconds = reader.GetInt64(6),
                indexes,
                operators,
                xmlSha256 = Convert.ToHexString(SHA256.HashData(bytes)),
                sanitizedXmlGzipBase64 = Convert.ToBase64String(compressed.ToArray())
            };
            Console.WriteLine("P09_PERFORMANCE_PLAN=" + JsonSerializer.Serialize(proof));
            plans.Add(new
            {
                proof.queryHash,
                proof.workloads,
                proof.kind,
                proof.executions,
                proof.lastLogicalReads,
                proof.lastReturnedRows,
                proof.lastElapsedMicroseconds,
                proof.indexes,
                proof.operators,
                proof.xmlSha256
            });
        }
        foreach (var workload in new[] { "Search", "AdminStores", "MerchantProducts", "StoreAnalytics", "ProductAnalytics" })
            Assert.Contains(workload, covered);
        foreach (var shape in new[] { "Analytics aggregate", "Full-text product search", "Product list", "Store query" })
            Assert.Contains(shape, shapes);
        return plans.ToArray();
    }
}
