using HawalekNow.Application.Shared.Messaging;

namespace HawalekNow.IntegrationTests.Fixtures.Outbox;

public sealed class RecoverableOutboxHandler : IOutboxHandler
{
    public string Kind => "test.recoverable.v1";
    public bool Fail { get; set; } = true;
    public bool Eligible { get; set; } = true;
    public int Calls { get; private set; }

    public Task<OutboxHandlingResult> HandleAsync(Guid messageId, string protectedPayload, CancellationToken cancellationToken)
    {
        Calls++;
        if (Fail)
            throw new InvalidOperationException("private-test-exception-must-not-be-persisted");
        return Task.FromResult(OutboxHandlingResult.Completed);
    }

    public Task<bool> CanRetryAsync(Guid messageId, string protectedPayload, CancellationToken cancellationToken) => Task.FromResult(Eligible);
}
