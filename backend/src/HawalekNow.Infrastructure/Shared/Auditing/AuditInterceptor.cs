using Microsoft.EntityFrameworkCore.Diagnostics;

namespace HawalekNow.Infrastructure.Shared.Auditing;

public sealed class AuditInterceptor(AuditService audit) : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        if (eventData.Context is { } context)
            audit.Capture(context);
        return result;
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        if (eventData.Context is { } context)
            audit.Capture(context);
        return ValueTask.FromResult(result);
    }
}
