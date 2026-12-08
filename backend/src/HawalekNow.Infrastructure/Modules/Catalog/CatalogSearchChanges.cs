using HawalekNow.Application.Modules.Search.Contracts;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Infrastructure.Shared.Messaging;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Modules.Catalog;

public sealed class CatalogSearchChanges : IOutboxChangeSource
{
    // Price, availability and freshness are read live. Updating them alone must
    // not enqueue a full-text rebuild; indexed text/eligibility changes do.
    public OutboxIntent? Capture(DbContext context) => context.ChangeTracker.Entries().Any(entry =>
        entry.State is EntityState.Added or EntityState.Modified or EntityState.Deleted &&
        (entry.Entity is Product && (entry.State != EntityState.Modified || entry.Properties.Any(property =>
            property.IsModified && property.Metadata.Name is nameof(Product.Name) or nameof(Product.Details) or nameof(Product.Notes) or
                nameof(Product.CategoryId) or nameof(Product.Status) or nameof(Product.DeletedAt) or nameof(Product.IsHidden) or nameof(Product.StoreId))) ||
            entry.Entity is ProductImage or Category or Activity ||
            entry.Entity is ProductListing && entry.State is EntityState.Added or EntityState.Deleted))
        ? new(SearchRefreshMessage.Kind, new SearchRefreshMessage()) : null;
}
