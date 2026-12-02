using System.Text.Json;
using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Domain.Modules.Identity;
using HawalekNow.Domain.Modules.Merchants;
using HawalekNow.Domain.Shared.Auditing;
using HawalekNow.Infrastructure.Modules.Identity;
using HawalekNow.Infrastructure.Modules.Merchants;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace HawalekNow.IntegrationTests.Fixtures.MerchantReviewPersistence;

internal sealed class FailAfterAuditSaved : SaveChangesInterceptor
{
    public bool SawBothRowsInsideTransaction { get; private set; }

    public override async ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
    {
        var context = eventData.Context!;
        var audit = context.ChangeTracker.Entries<AuditEntry>().Select(entry => entry.Entity).SingleOrDefault();
        if (audit is null)
            return result;
        SawBothRowsInsideTransaction = context.Database.CurrentTransaction is not null && await context.Set<AuditEntry>().AsNoTracking().AnyAsync(item => item.Id == audit.Id, cancellationToken) && await context.Set<MerchantAccount>().AsNoTracking().AnyAsync(item => item.Id == audit.TargetId && item.Status == MerchantApprovalStatus.Rejected, cancellationToken);
        throw new IOException("Test-only failure after successful SQL SaveChanges.");
    }
}
