using HawalekNow.Application.Modules.Search.Contracts;
using HawalekNow.Domain.Modules.Identity;
using HawalekNow.Infrastructure.Shared.Messaging;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Modules.Identity;

public sealed class AccountSearchChanges : IOutboxChangeSource
{
    public OutboxIntent? Capture(DbContext context) => context.ChangeTracker.Entries<ApplicationUser>().Any(entry =>
        entry.Entity.AccountType == AccountType.Merchant &&
        (entry.State == EntityState.Deleted || entry.State == EntityState.Modified &&
            entry.Property(value => value.AccessStatus).OriginalValue != entry.Property(value => value.AccessStatus).CurrentValue))
        ? new(SearchRefreshMessage.Kind, new SearchRefreshMessage()) : null;
}
