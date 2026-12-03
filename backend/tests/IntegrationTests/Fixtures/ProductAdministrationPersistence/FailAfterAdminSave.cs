using System.Text.Json;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Shared.Auditing;
using HawalekNow.Infrastructure.Modules.Identity;
using HawalekNow.Infrastructure.Shared.Messaging;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

using static HawalekNow.IntegrationTests.ProductAdministrationPersistenceTests;

namespace HawalekNow.IntegrationTests.Fixtures.ProductAdministrationPersistence;

internal sealed class FailAfterAdminSave(Guid[] beforeIds, string before) : SaveChangesInterceptor
{
    public bool SawSavedContentAndAudit { get; private set; }

    public override async ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
    {
        var context = (HawalekDbContext)eventData.Context!;
        var audit = await context.Set<AuditEntry>().AsNoTracking().SingleAsync(value => !beforeIds.Contains(value.Id), cancellationToken);
        SawSavedContentAndAudit = context.Database.CurrentTransaction is not null && audit.Operation.StartsWith("Product.Admin.", StringComparison.Ordinal) && audit.Reason == "test reason" && await context.Set<Product>().AsNoTracking().AnyAsync(value => value.Id == audit.TargetId, cancellationToken) && before != await SnapshotAsync(context);
        throw new DbUpdateException("Test-only failure after real administrative content and audit SQL.");
    }
}
