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

internal sealed class FailAfterPurgeSave(Guid id) : SaveChangesInterceptor
{
    public bool SawDeletedMetadataAndIntents { get; private set; }

    public override async ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
    {
        var context = (HawalekDbContext)eventData.Context!;
        SawDeletedMetadataAndIntents = context.Database.CurrentTransaction is not null && !await context.Set<Product>().AnyAsync(value => value.Id == id, cancellationToken) && await context.Set<AuditEntry>().AnyAsync(value => value.TargetId == id && value.Operation == "Product.Purge", cancellationToken) && await context.Set<OutboxMessage>().CountAsync(value => value.Kind == StoredImageDeleteHandler.KindName, cancellationToken) == 2;
        throw new DbUpdateException("Test-only failure after real product purge SQL.");
    }
}
