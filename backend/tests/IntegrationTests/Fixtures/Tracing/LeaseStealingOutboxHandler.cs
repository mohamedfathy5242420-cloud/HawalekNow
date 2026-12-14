using HawalekNow.Application.Shared.Messaging;
using HawalekNow.Infrastructure.Shared.Messaging;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.IntegrationTests.Fixtures.Tracing;

public sealed class LeaseStealingOutboxHandler(SqlDatabase database) : IOutboxHandler
{
    public string Kind => "test.lease-stealing.v1";
    public Guid NewLease { get; } = Guid.NewGuid();
    public async Task<OutboxHandlingResult> HandleAsync(Guid messageId, string protectedPayload, CancellationToken cancellationToken)
    {
        await using var other = database.CreateContext();
        await other.Set<OutboxMessage>().Where(value => value.Id == messageId)
            .ExecuteUpdateAsync(setters => setters.SetProperty(value => value.LeaseId, NewLease), cancellationToken);
        return OutboxHandlingResult.Completed;
    }
}
