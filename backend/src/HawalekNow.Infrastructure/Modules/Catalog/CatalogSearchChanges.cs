using HawalekNow.Application.Modules.Search.Contracts;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Infrastructure.Shared.Messaging;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Modules.Catalog;

public sealed class CatalogSearchChanges : IOutboxChangeSource
{
    public OutboxIntent? Capture(DbContext context) => context.ChangeTracker.Entries().Any(entry =>
        entry.State is EntityState.Added or EntityState.Modified or EntityState.Deleted &&
        entry.Entity is Product or ProductListing or ProductImage or Category or Activity)
        ? new(SearchRefreshMessage.Kind, new SearchRefreshMessage()) : null;
}
