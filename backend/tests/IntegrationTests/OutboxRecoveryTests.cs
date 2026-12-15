using HawalekNow.Application.Shared.Results;
using HawalekNow.Domain.Shared.Auditing;
using HawalekNow.Infrastructure.Shared.Messaging;
using HawalekNow.IntegrationTests.Fixtures.Outbox;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.IntegrationTests;

public sealed class OutboxRecoveryTests : IAsyncLifetime
{
    private readonly SqlDatabase database = new();
    private readonly ManualTimeProvider clock = new(DateTimeOffset.UtcNow);
    public Task InitializeAsync() => database.InitializeAsync();
    public Task DisposeAsync() => database.DisposeAsync();

    [Fact]
    public async Task Crash_at_tenth_attempt_dead_letters_without_an_eleventh_delivery()
    {
        await using var context = database.CreateContext();
        var row = new OutboxMessage
        {
            Kind = "test.recoverable.v1",
            ProtectedPayload = "encrypted-fixture",
            CreatedAt = clock.GetUtcNow(),
            NextAttemptAt = clock.GetUtcNow(),
            State = OutboxState.Processing,
            Attempts = 10,
            LeaseId = Guid.NewGuid(),
            LeaseUntil = clock.GetUtcNow().AddTicks(-1)
        };
        context.Add(row);
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();
        var handler = new RecoverableOutboxHandler();
        await new OutboxPump(context, [handler], clock).RunAsync(default);
        var saved = await context.Set<OutboxMessage>().SingleAsync();
        Assert.Equal(OutboxState.Failed, saved.State);
        Assert.Equal(10, saved.Attempts);
        Assert.Equal("delivery.exhausted", saved.LastFailureCode);
        Assert.Null(saved.LeaseId);
        Assert.Equal(0, handler.Calls);
    }

    [Fact]
    public async Task Poison_budget_and_safe_failure_code_survive_fresh_worker_scopes()
    {
        var handler = new RecoverableOutboxHandler();
        await using (var setup = database.CreateContext())
        {
            setup.Add(new OutboxMessage { Kind = handler.Kind, ProtectedPayload = "encrypted-fixture", CreatedAt = clock.GetUtcNow(), NextAttemptAt = clock.GetUtcNow() });
            await setup.SaveChangesAsync();
        }
        for (var attempt = 0; attempt < 12; attempt++)
        {
            await using var worker = database.CreateContext();
            await new OutboxPump(worker, [handler], clock).RunAsync(default);
            clock.Advance(TimeSpan.FromMinutes(6));
        }
        await using var read = database.CreateContext();
        var saved = await read.Set<OutboxMessage>().SingleAsync();
        Assert.Equal(OutboxState.Failed, saved.State);
        Assert.Equal(10, saved.Attempts);
        Assert.Equal(10, handler.Calls);
        Assert.Equal("delivery.failed", saved.LastFailureCode);
    }

    [Fact]
    public async Task Expired_lease_has_a_new_fence_and_rejects_the_old_workers_acknowledgement()
    {
        await using var first = database.CreateContext();
        first.Add(new OutboxMessage { Kind = "test.recoverable.v1", ProtectedPayload = "encrypted-fixture", CreatedAt = clock.GetUtcNow(), NextAttemptAt = clock.GetUtcNow() });
        await first.SaveChangesAsync();
        first.ChangeTracker.Clear();
        var claimed = await new OutboxPump(first, [], clock).ClaimAsync(default);
        Assert.NotNull(claimed);
        await using var second = database.CreateContext();
        Assert.Null(await new OutboxPump(second, [], clock).ClaimAsync(default));
        clock.Advance(TimeSpan.FromMinutes(2));
        var reclaimed = await new OutboxPump(second, [], clock).ClaimAsync(default);
        Assert.NotNull(reclaimed);
        Assert.NotEqual(claimed.LeaseId, reclaimed.LeaseId);
        Assert.Equal(2, reclaimed.Attempts);
        Assert.Equal(0, await first.Set<OutboxMessage>().Where(value => value.Id == claimed.Id && value.LeaseId == claimed.LeaseId)
            .ExecuteUpdateAsync(setters => setters.SetProperty(value => value.State, OutboxState.Sent)));
    }

    [Fact]
    public async Task Recovery_checks_version_eligibility_and_budget_and_its_audit_rolls_back_atomically()
    {
        var handler = new RecoverableOutboxHandler();
        var actor = Guid.NewGuid();
        var id = Guid.NewGuid();
        await using (var setup = database.CreateContext())
        {
            setup.Add(new OutboxMessage { Id = id, Kind = handler.Kind, ProtectedPayload = "encrypted-fixture", CreatedAt = clock.GetUtcNow(), NextAttemptAt = clock.GetUtcNow(), State = OutboxState.Failed, Attempts = 10 });
            await setup.SaveChangesAsync();
        }
        await using (var mutation = database.CreateContext())
        {
            var recovery = new OutboxRecovery(mutation, [handler], clock);
            await Assert.ThrowsAsync<InvalidOperationException>(() => recovery.RetryInsideTransactionAsync(actor, id, "", "reason", default));
            await using var transaction = await mutation.BeginAsync();
            var row = await mutation.Set<OutboxMessage>().SingleAsync();
            Assert.Equal(ErrorKind.Conflict, (await recovery.RetryInsideTransactionAsync(actor, id, Convert.ToBase64String(new byte[8]), "reason", default)).Error!.Kind);
            handler.Eligible = false;
            Assert.Equal(ErrorKind.Conflict, (await recovery.RetryInsideTransactionAsync(actor, id, Convert.ToBase64String(row.RowVersion), "reason", default)).Error!.Kind);
            handler.Eligible = true;
            Assert.True((await recovery.RetryInsideTransactionAsync(actor, id, Convert.ToBase64String(row.RowVersion), "reason", default)).IsSuccess);
            await mutation.SaveChangesAsync();
        }
        await using (var read = database.CreateContext())
        {
            Assert.Equal(OutboxState.Failed, (await read.Set<OutboxMessage>().SingleAsync()).State);
            Assert.False(await read.Set<AuditEntry>().AnyAsync());
        }
        for (var retry = 0; retry < 4; retry++)
        {
            await using var mutation = database.CreateContext();
            await using var transaction = await mutation.BeginAsync();
            var row = await mutation.Set<OutboxMessage>().SingleAsync();
            var result = await new OutboxRecovery(mutation, [handler], clock)
                .RetryInsideTransactionAsync(actor, id, Convert.ToBase64String(row.RowVersion), "reviewed transient failure", default);
            if (retry == 3)
                Assert.Equal(ErrorKind.Conflict, result.Error!.Kind);
            else
            {
                Assert.True(result.IsSuccess);
                await mutation.SaveChangesAsync();
                await transaction.CommitAsync();
                await mutation.Set<OutboxMessage>().ExecuteUpdateAsync(setters => setters.SetProperty(value => value.State, OutboxState.Failed));
            }
        }
        await using var final = database.CreateContext();
        Assert.Equal(3, await final.Set<AuditEntry>().CountAsync());
        Assert.Equal(3, (await final.Set<OutboxMessage>().SingleAsync()).RecoveryAttempts);
    }
}
