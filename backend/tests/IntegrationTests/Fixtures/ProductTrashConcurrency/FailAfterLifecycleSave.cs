using System.Data.Common;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Shared.Auditing;
using HawalekNow.Infrastructure.Modules.Identity;
using HawalekNow.Infrastructure.Shared.Messaging;
using HawalekNow.Infrastructure.Shared.Persistence;
using HawalekNow.Infrastructure.Shared.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace HawalekNow.IntegrationTests.Fixtures.ProductTrashConcurrency;

internal sealed class FailAfterLifecycleSave(Guid id, string operation) : SaveChangesInterceptor
{
    public bool SawPersistedChanges { get; private set; }

    public override async ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
    {
        var context = (HawalekDbContext)eventData.Context!;
        SawPersistedChanges = context.Database.CurrentTransaction is not null && await context.Set<AuditEntry>().AnyAsync(value => value.TargetId == id && value.Operation == operation, cancellationToken) && await context.Set<Product>().AnyAsync(value => value.Id == id && (operation == "Product.Delete" ? value.DeletedAt != null : value.DeletedAt == null), cancellationToken);
        throw new DbUpdateException("Test-only failure after persisted lifecycle and audit.");
    }
}
