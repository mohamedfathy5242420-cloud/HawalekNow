using Serilog.Core;
using Serilog.Events;

namespace HawalekNow.IntegrationTests.Fixtures.Pipeline;

public sealed class EventSink : ILogEventSink, IDisposable
{
    private readonly System.Collections.Concurrent.ConcurrentQueue<LogEvent> events = new();
    private int disposeCount;
    public LogEvent[] Events => events.ToArray();
    public int DisposeCount => Volatile.Read(ref disposeCount);

    public void Emit(LogEvent logEvent) => events.Enqueue(logEvent);
    public void Dispose() => Interlocked.Increment(ref disposeCount);
}
