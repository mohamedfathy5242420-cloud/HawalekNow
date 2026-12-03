using System.Net;
using System.Net.Http.Json;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Modules.Identity;
using HawalekNow.Domain.Modules.Merchants;
using HawalekNow.Domain.Shared.Auditing;
using HawalekNow.Infrastructure.Modules.Merchants;
using HawalekNow.Infrastructure.Shared.Messaging;
using HawalekNow.Infrastructure.Shared.Persistence;
using HawalekNow.Infrastructure.Shared.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace HawalekNow.IntegrationTests.Fixtures.ProductAvailability;

internal sealed class FailAfterPriceSaved(Guid productId, Guid listingId, DateTimeOffset expectedTime) : SaveChangesInterceptor
{
    public bool SawAllChanges { get; private set; }

    public override async ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
    {
        var context = (HawalekDbContext)eventData.Context!;
        SawAllChanges = context.Database.CurrentTransaction is not null && await context.Set<ProductListing>().AsNoTracking().AnyAsync(value => value.Id == listingId && value.Price == 250 && value.Availability == HawalekNow.Domain.Modules.Catalog.ProductAvailability.Limited && value.LastUpdatedAt == expectedTime, cancellationToken) && await context.Set<Product>().AsNoTracking().AnyAsync(value => value.Id == productId && value.Status == ProductStatus.Published && value.LastUpdatedAt == expectedTime, cancellationToken) && await context.Set<AuditEntry>().AnyAsync(value => value.TargetId == productId && value.Operation == "Product.Listing.Edit", cancellationToken);
        throw new DbUpdateException("Test-only failure after persisted published price/product/audit, before Commit.");
    }
}
