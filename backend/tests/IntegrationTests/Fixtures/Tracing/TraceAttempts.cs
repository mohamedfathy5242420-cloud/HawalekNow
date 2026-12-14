namespace HawalekNow.IntegrationTests.Fixtures.Tracing;

public sealed class TraceAttempts
{
    private int attempts;
    public int Calls => Volatile.Read(ref attempts);
    public bool FailFirst() => Interlocked.Increment(ref attempts) == 1;
}
