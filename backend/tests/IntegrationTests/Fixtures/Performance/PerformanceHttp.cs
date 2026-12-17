using System.Diagnostics;
using System.Text.Json;

namespace HawalekNow.IntegrationTests.Fixtures.Performance;

public static class PerformanceHttp
{
    public static async Task<PerformanceMeasurement> MeasureAsync(string name, HttpClient client,
        Func<int, string> route, Func<JsonElement, bool> validate, int concurrency, int warmup, int samples,
        PerformanceCommandRecorder recorder)
    {
        for (var index = 0; index < warmup; index++)
        {
            using var response = await client.GetAsync(route(index));
            Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            Assert.True(validate(json.RootElement), "Warmup response violated the workload contract.");
        }
        var latencies = new double[samples];
        var errors = 0;
        recorder.Workload = name;
        var elapsed = Stopwatch.StartNew();
        try
        {
            await Parallel.ForEachAsync(Enumerable.Range(0, samples), new ParallelOptions { MaxDegreeOfParallelism = concurrency }, async (index, cancellation) =>
            {
                var timer = Stopwatch.StartNew();
                try
                {
                    using var response = await client.GetAsync(route(index), cancellation);
                    using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync(cancellation));
                    if (response.StatusCode != System.Net.HttpStatusCode.OK || !validate(json.RootElement))
                        Interlocked.Increment(ref errors);
                }
                catch (Exception error) when (error is HttpRequestException or TaskCanceledException or JsonException or InvalidOperationException or KeyNotFoundException)
                {
                    Interlocked.Increment(ref errors);
                }
                finally
                {
                    latencies[index] = timer.Elapsed.TotalMilliseconds;
                }
            });
        }
        finally
        {
            elapsed.Stop();
            recorder.Workload = null;
        }
        var ordered = latencies.Order().ToArray();
        return new(name, concurrency, warmup, samples, latencies, ordered[(int)Math.Ceiling(samples * 0.95) - 1],
            ordered[^1], elapsed.Elapsed.TotalMilliseconds, samples / elapsed.Elapsed.TotalSeconds,
            errors, 2000, 5000, 2);
    }
}
