using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Modules.Identity;
using HawalekNow.Domain.Modules.Merchants;
using HawalekNow.Domain.Shared.Auditing;
using HawalekNow.Infrastructure.Shared.Persistence;
using HawalekNow.Infrastructure.Shared.Storage;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace HawalekNow.IntegrationTests.Fixtures.ActivityChangePersistence;

internal sealed class FailAfterApprovalSaved(Guid requestId, Guid storeId, Guid activityId) : SaveChangesInterceptor
{
    public bool SawAllInsideTransaction { get; private set; }

    public override async ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
    {
        if (eventData.Context is HawalekDbContext context)
        {
            SawAllInsideTransaction = context.Database.CurrentTransaction is not null && await context.Set<Store>().AsNoTracking().AnyAsync(value => value.Id == storeId && value.ActivityId == activityId, cancellationToken) && await context.Set<StoreActivityChange>().AsNoTracking().AnyAsync(value => value.Id == requestId && value.Status == ActivityChangeStatus.Approved, cancellationToken) && await context.Set<AuditEntry>().AnyAsync(value => value.TargetId == storeId && value.Operation == "Store.ActivityChange.Approve", cancellationToken);
            throw new IOException("test-only failure after real activity approval Save");
        }

        return result;
    }
}
