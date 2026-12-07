using HawalekNow.Application.Modules.Search.Contracts;
using HawalekNow.Domain.Modules.Merchants;
using HawalekNow.Infrastructure.Shared.Messaging;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Modules.Merchants;

public sealed class MerchantSearchChanges : IOutboxChangeSource
{
    public OutboxIntent? Capture(DbContext context) => context.ChangeTracker.Entries().Any(entry =>
        entry.State is EntityState.Added or EntityState.Modified or EntityState.Deleted &&
        (entry.Entity is Store or MerchantBranch || entry.Entity is MerchantAccount && entry.State != EntityState.Added))
        ? new(SearchRefreshMessage.Kind, new SearchRefreshMessage()) : null;
}
