using HawalekNow.Domain.Modules.Notifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace HawalekNow.IntegrationTests.Fixtures.Notifications;

public sealed class RejectNotificationAcceptance : SaveChangesInterceptor
{
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData,
        InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        if (eventData.Context!.ChangeTracker.Entries<ReportNotification>().Any(value => value.State == EntityState.Modified && value.Entity.SmtpAcceptedAt is not null))
            throw new DbUpdateException("Injected acceptance-marker save failure.");
        return ValueTask.FromResult(result);
    }
}
