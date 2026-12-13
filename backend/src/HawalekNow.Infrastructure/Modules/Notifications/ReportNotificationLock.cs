using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Modules.Notifications;

public sealed class ReportNotificationLock(HawalekDbContext context)
{
    public Task AcquireAsync(Guid reportId, CancellationToken cancellationToken)
    {
        if (reportId == Guid.Empty || context.Database.CurrentTransaction is null)
            throw new InvalidOperationException("Notification locking requires a report and owning transaction.");
        return context.Database.ExecuteSqlInterpolatedAsync($"""
            DECLARE @result int;
            EXEC @result = sys.sp_getapplock @Resource={"report-notification:" + reportId.ToString("N")}, @LockMode=N'Exclusive', @LockOwner=N'Transaction', @LockTimeout=10000;
            IF @result < 0 THROW 51031, N'Notification lock unavailable.', 1;
            """, cancellationToken);
    }
}
