using System.Diagnostics;
using System.Text.Json;
using HawalekNow.Application.Modules.Search.Abstractions;
using HawalekNow.Application.Modules.Search.Models;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit.Abstractions;

namespace HawalekNow.IntegrationTests;

public sealed class SearchPerformanceTests(SqlDatabase database, ITestOutputHelper output) : IClassFixture<SqlDatabase>
{
    [Fact]
    public async Task Documented_corpus_measures_service_latency_population_and_actual_execution_plans()
    {
        var recorder = new SearchSqlRecorder();
        await using var factory = new IdentityApiFactory(database, configure: services =>
            services.AddDbContext<HawalekDbContext>(options => options.AddInterceptors(recorder)));
        var seed = await SearchPerformanceTestData.CreateAsync(database, factory);
        var directory = Environment.GetEnvironmentVariable("HAWALEKNOW_P06_ARTIFACT_DIR");
        var scenarios = new Dictionary<string, SearchOptions>
        {
            ["precise-broad"] = new("cotton", 0, 0),
            ["area-broad"] = new("cotton", AreaId: seed.Source.Branches[0].AreaId),
            ["precise-selective"] = new("cotton item 0001", 0, 0)
        };
        var measurements = new List<object>();
        var plans = new List<object>();
        foreach (var scenario in scenarios)
        {
            for (var warmup = 0; warmup < 3; warmup++)
                await QueryAsync(factory, scenario.Value);
            var samples = new List<double>();
            for (var iteration = 0; iteration < 20; iteration++)
            {
                var timer = Stopwatch.StartNew();
                var page = await QueryAsync(factory, scenario.Value);
                timer.Stop();
                Assert.InRange(page.Items.Length, 1, 20);
                samples.Add(timer.Elapsed.TotalMilliseconds);
            }
            var sorted = samples.Order().ToArray();
            measurements.Add(new
            {
                name = scenario.Key,
                warmups = 3,
                iterations = samples.Count,
                medianNearestRankMs = sorted[9],
                p95NearestRankMs = sorted[18],
                minimumMs = sorted[0],
                maximumMs = sorted[^1],
                samplesMs = samples
            });
            Assert.NotNull(recorder.LastPage);
            plans.Add(await SearchPlanProbe.CaptureAsync(database.ConnectionString, recorder.LastPage, scenario.Key, directory));
            Assert.NotNull(recorder.LastScope);
            plans.Add(await SearchPlanProbe.CaptureAsync(database.ConnectionString, recorder.LastScope, scenario.Key + "-scope", directory));
        }
        using var scope = factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<HawalekDbContext>();
        var version = await context.Database.SqlQueryRaw<string>("SELECT CONVERT(nvarchar(40),SERVERPROPERTY('ProductVersion')) AS [Value]").SingleAsync();
        var report = new
        {
            measuredAtUtc = DateTimeOffset.UtcNow,
            sqlVersion = version,
            logicalProcessors = Environment.ProcessorCount,
            corpus = new { products = seed.Products, listings = seed.Listings, branches = seed.Branches, stores = 1, categories = 1, activeSynonymGroups = 0 },
            projectionRefreshMs = seed.ProjectionMilliseconds,
            subsequentFullTextPopulationWaitMs = seed.PopulationMilliseconds,
            measurements,
            plans,
            limits = "Local synthetic warm service+SQL timings; includes eligibility/reference reads and a read transaction. Excludes HTTP, network, image IO, concurrent write load, large category/synonym trees and production capacity/SLA claims."
        };
        var json = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });
        output.WriteLine("P06_PERFORMANCE " + json);
        if (directory is not null)
        {
            Directory.CreateDirectory(directory);
            await File.WriteAllTextAsync(Path.Combine(directory, "measurements.json"), json);
        }
    }

    private static async Task<SearchPage<ProductSearchResult>> QueryAsync(IdentityApiFactory factory, SearchOptions options)
    {
        using var scope = factory.Services.CreateScope();
        var result = await scope.ServiceProvider.GetRequiredService<ISearchService>().SearchAsync(options, CancellationToken.None);
        Assert.True(result.IsSuccess);
        return result.Value;
    }
}
