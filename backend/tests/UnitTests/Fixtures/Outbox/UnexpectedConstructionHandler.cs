using HawalekNow.Application.Shared.Messaging;

namespace HawalekNow.UnitTests.Fixtures.Outbox;

public sealed class UnexpectedConstructionHandler : IOutboxHandler
{
    public UnexpectedConstructionHandler() => throw new InvalidOperationException("Handler construction is forbidden while inspecting metadata.");
    public string Kind => "test.unexpected-construction.v1";
    public Task<OutboxHandlingResult> HandleAsync(Guid messageId, string protectedPayload, CancellationToken cancellationToken) => throw new NotSupportedException();
}
