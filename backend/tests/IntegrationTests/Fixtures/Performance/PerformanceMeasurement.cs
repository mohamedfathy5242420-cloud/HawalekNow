namespace HawalekNow.IntegrationTests.Fixtures.Performance;

public sealed record PerformanceMeasurement(string Name, int Concurrency, int Warmup, int Samples,
    double[] LatenciesMs, double P95Ms, double MaximumMs, double ElapsedMs, double Throughput,
    int Errors, double P95LimitMs, double MaximumLimitMs, double MinimumThroughput)
{
    public bool Passed => Samples > 0 && LatenciesMs.Length == Samples && Errors == 0 &&
        P95Ms <= P95LimitMs && MaximumMs <= MaximumLimitMs && Throughput >= MinimumThroughput;
}
