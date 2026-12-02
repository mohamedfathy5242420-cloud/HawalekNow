using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Modules.Identity;
using HawalekNow.Domain.Modules.Merchants;
using HawalekNow.Domain.Shared.Auditing;
using HawalekNow.Infrastructure.Modules.Catalog;
using HawalekNow.Infrastructure.Modules.Identity;
using HawalekNow.Infrastructure.Modules.Merchants;
using HawalekNow.Infrastructure.Shared.Persistence;
using HawalekNow.Infrastructure.Shared.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace HawalekNow.IntegrationTests.Fixtures.ProductDraftPersistence;

internal sealed class FailAfterProductSaved : SaveChangesInterceptor
{
    public bool SawProductAndAudit { get; private set; }
    public Guid ProductId { get; private set; }

    public override async ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
    {
        var context = (HawalekDbContext)eventData.Context!;
        var product = context.ChangeTracker.Entries<Product>().SingleOrDefault()?.Entity;
        if (product is null)
            return result;
        ProductId = product.Id;
        SawProductAndAudit = context.Database.CurrentTransaction is not null && await context.Set<Product>().AsNoTracking().AnyAsync(value => value.Id == product.Id, cancellationToken) && await context.Set<AuditEntry>().AsNoTracking().AnyAsync(value => value.TargetId == product.Id && value.Operation == "Product.CreateDraft", cancellationToken);
        throw new DbUpdateException("Test-only failure after persisted product and audit before commit.");
    }
}
