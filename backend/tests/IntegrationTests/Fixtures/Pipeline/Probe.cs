namespace HawalekNow.IntegrationTests.Fixtures.Pipeline;

public sealed class Probe
{
    public int HandlerCalls;
    public List<string> Trace { get; } = [];
    public List<CancellationToken> Tokens { get; } = [];

    public EventSink? Sink;
    public Exception? Error;
    public CancellationTokenSource? Cancel;
    public bool CancelInValidation;
}
