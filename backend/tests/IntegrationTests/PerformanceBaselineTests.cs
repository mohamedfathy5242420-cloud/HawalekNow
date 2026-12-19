using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using HawalekNow.Infrastructure.Shared.Persistence;
using HawalekNow.IntegrationTests.Fixtures.Performance;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.IntegrationTests;

[Collection(PerformanceCollection.Name)]
public sealed class PerformanceBaselineTests : IAsyncLifetime
{
    private readonly SqlDatabase database = new();
    public Task InitializeAsync() => database.InitializeAsync();
    public Task DisposeAsync() => database.DisposeAsync();

    [Fact]
    public async Task Real_HTTPS_SQL_and_Hangfire_baselines_obey_predeclared_thresholds_on_diverse_data()
    {
        using var files = new PerformanceFiles();
        var recorder = new PerformanceCommandRecorder(new SqlConnectionStringBuilder(database.ConnectionString).InitialCatalog);
        var settings = new Dictionary<string, string?>
        {
            ["FileStorage:Root"] = files.Images,
            ["Background:Enabled"] = "false",
            ["Email:SmtpPort"] = MailpitProbe.SmtpPort.ToString(System.Globalization.CultureInfo.InvariantCulture)
        };
        await using var api = new TestHttpsClient(database, settings: settings,
            configure: services => services.AddDbContext<HawalekDbContext>(options => options.AddInterceptors(recorder)));
        var measurements = new List<PerformanceMeasurement>();
        var evidence = new Dictionary<string, object?>
        {
            ["schema"] = 1,
            ["kind"] = "Real HTTPS SQL FTS and Hangfire performance baseline",
            ["sourceHead"] = Environment.GetEnvironmentVariable("GITHUB_SHA") ?? "Local working tree",
            ["status"] = "Failed",
            ["http"] = measurements,
            ["environment"] = new
            {
                os = RuntimeInformation.OSDescription,
                runtime = RuntimeInformation.FrameworkDescription,
                architecture = RuntimeInformation.ProcessArchitecture.ToString(),
                processors = Environment.ProcessorCount,
                availableMemoryBytes = GC.GetGCMemoryInfo().TotalAvailableMemoryBytes,
                runnerImageVersion = Environment.GetEnvironmentVariable("ImageVersion"),
                sqlMemoryLimitRequestedMb = 2048,
                scheduling = "Only this benchmark collection isolated from other xUnit collections; measured concurrency1/4 and all existing race assertions retained"
            }
        };
        try
        {
            var data = await PerformanceData.CreateAsync(database, api.Factory);
            evidence["dataset"] = new
            {
                stores = 12,
                branches = 36,
                products = 300,
                publishedProducts = 300,
                listings = 900,
                activities = 3,
                categories = 6,
                synonymGroups = 3,
                areas = 2,
                analyticsRows = 12000,
                actors = "Synthetic independent anonymous/registered hashes, equal flags; no real users",
                preparation = "Existing Identity test fixture plus validated Domain constructors and direct owned SQL context; no production seed changes",
                images = "Valid image metadata only; no image-transfer latency claim"
            };
            var root = RepositoryRoot();
            evidence["thresholds"] = new
            {
                initialHead = "f873b041281b0a224a3eab1f5391701103b70b43",
                planSha256 = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(root, "planning", "phase-09", "PERFORMANCE_PLAN.md")))),
                httpP95Ms = 2000,
                httpMaximumMs = 5000,
                httpMinimumRequestsPerSecond = 2,
                outbox25MaximumMs = 25000,
                outboxMinimumMessagesPerSecond = 1,
                searchJobP95Ms = 5000,
                searchJobMaximumMs = 10000,
                searchJobMinimumPerSecond = 0.2,
                declaredBeforeMeasurement = true
            };
            await using (var sql = new SqlConnection(database.ConnectionString))
            {
                await sql.OpenAsync();
                await using var version = sql.CreateCommand();
                version.CommandText = "SELECT CAST(SERVERPROPERTY('ProductVersion') AS nvarchar(128))";
                evidence["sqlVersion"] = (string)(await version.ExecuteScalarAsync())!;
            }
            using var merchant = api.CreateClient();
            using var admin = api.CreateClient();
            await MerchantTestAccounts.LoginAsync(merchant, data.Owners[0]);
            await MerchantTestAccounts.LoginAsync(admin, data.Admin);
            foreach (var concurrency in new[] { 1, 4 })
            {
                string Search(int index) => (index % 4) switch
                {
                    0 => $"/api/v1/search/products?areaId={data.Areas[0].Area}&text=handset&pageSize=20",
                    1 => "/api/v1/search/products?latitude=30.0444&longitude=31.2357&text=perfphone&sort=Nearest&pageSize=20",
                    2 => $"/api/v1/search/products?areaId={data.Areas[0].Area}&text=seating&sort=PriceAscending&pageSize=20",
                    _ => $"/api/v1/search/products?latitude=30.0444&longitude=31.2357&categoryId={data.Categories[0].Id}&text=handset&pageSize=20"
                };
                measurements.Add(await PerformanceHttp.MeasureAsync("Search", api.Client, Search,
                    json => json.GetProperty("items").GetArrayLength() is > 0 and <= 20,
                    concurrency, 4, 20, recorder));
                measurements.Add(await PerformanceHttp.MeasureAsync("AdminStores", admin, _ => "/api/v1/admin/stores?page=1&pageSize=25",
                    json => json.GetProperty("items").GetArrayLength() == 12,
                    concurrency, 5, 40, recorder));
                measurements.Add(await PerformanceHttp.MeasureAsync("MerchantProducts", merchant,
                    _ => $"/api/v1/merchants/stores/{data.Stores[0].Id}/products?page=1&pageSize=20",
                    json => json.GetProperty("items").GetArrayLength() == 20 && json.GetProperty("hasMore").GetBoolean(),
                    concurrency, 5, 40, recorder));
                measurements.Add(await PerformanceHttp.MeasureAsync("StoreAnalytics", merchant,
                    _ => $"/api/v1/me/analytics/stores/{data.Stores[0].Id}", ValidStoreCounts,
                    concurrency, 5, 40, recorder));
                measurements.Add(await PerformanceHttp.MeasureAsync("ProductAnalytics", merchant,
                    _ => $"/api/v1/me/analytics/stores/{data.Stores[0].Id}/products?page=1&pageSize=20",
                    json => json.GetProperty("items").GetArrayLength() == 20 && json.GetProperty("total").GetInt64() == 25,
                    concurrency, 5, 40, recorder));
            }
            evidence["plans"] = await PerformancePlans.CaptureAsync(database, recorder);
            var jobs = await PerformanceJobs.MeasureAsync(database, api.Factory, data, settings);
            evidence["jobs"] = jobs;
            var jobJson = JsonSerializer.SerializeToElement(jobs, new JsonSerializerOptions(JsonSerializerDefaults.Web));
            var passed = measurements.Count == 10 && measurements.All(value => value.Passed) &&
                jobJson.GetProperty("outbox").GetProperty("passed").GetBoolean() &&
                jobJson.GetProperty("search").GetProperty("passed").GetBoolean();
            evidence["status"] = passed ? "Passed" : "Failed";
            WriteEvidence(evidence);
            Assert.True(passed, "A predeclared performance threshold or correctness condition failed. Inspect the preserved samples; do not move the threshold.");
        }
        catch (Exception error)
        {
            evidence["status"] = "Failed";
            evidence["errorType"] = error.GetType().Name;
            WriteEvidence(evidence);
            throw;
        }
    }

    private static bool ValidStoreCounts(JsonElement json)
    {
        var counts = json.GetProperty("counts");
        return counts.GetProperty("productViews").GetInt64() + counts.GetProperty("phoneClicks").GetInt64() +
            counts.GetProperty("whatsAppClicks").GetInt64() + counts.GetProperty("searchImpressions").GetInt64() == 1000 &&
            !json.TryGetProperty("events", out _) && !json.TryGetProperty("visitorId", out _);
    }

    private static string RepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "global.json")))
            directory = directory.Parent;
        return directory?.FullName ?? throw new InvalidOperationException("Cannot locate the verification plan.");
    }

    private static void WriteEvidence(Dictionary<string, object?> evidence) =>
        Console.WriteLine("P09_PERFORMANCE_PROOF=" + JsonSerializer.Serialize(evidence, new JsonSerializerOptions(JsonSerializerDefaults.Web)));
}
