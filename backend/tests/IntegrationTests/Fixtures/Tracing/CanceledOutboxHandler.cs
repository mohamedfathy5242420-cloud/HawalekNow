using HawalekNow.Application.Shared.Messaging;

namespace HawalekNow.IntegrationTests.Fixtures.Tracing;

public sealed class CanceledOutboxHandler(CancellationTokenSource cancellation) : IOutboxHandler
{
    public string Kind => "test.canceled.v1";
    public OperationCanceledException? Error { get; private set; }
    public Task<OutboxHandlingResult> HandleAsync(Guid messageId, string protectedPayload, CancellationToken cancellationToken)
    {
        cancellation.Cancel();
        Error = new OperationCanceledException("private-cancellation-sentinel", cancellationToken);
        throw Error;
    }
}
