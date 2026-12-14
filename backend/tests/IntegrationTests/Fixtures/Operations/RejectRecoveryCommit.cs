using HawalekNow.Infrastructure.Shared.Messaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace HawalekNow.IntegrationTests.Fixtures.Operations;

public sealed class RejectRecoveryCommit : SaveChangesInterceptor
{
    public int ActualSaves { get; private set; }

    public override ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
    {
        if (eventData.Context!.ChangeTracker.Entries<OutboxMessage>().Any(value => value.Entity.RecoveryAttempts > 0))
        {
            ActualSaves++;
            throw new DbUpdateException("Injected failure after the actual recovery and audit SQL save.");
        }
        return ValueTask.FromResult(result);
    }
}
