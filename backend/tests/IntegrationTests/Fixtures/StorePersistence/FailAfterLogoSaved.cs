using System.Data.Common;
using HawalekNow.Application.Modules.Merchants;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Application.Shared.Storage;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Modules.Identity;
using HawalekNow.Domain.Modules.Merchants;
using HawalekNow.Domain.Shared.Auditing;
using HawalekNow.Infrastructure.Modules.Merchants;
using HawalekNow.Infrastructure.Modules.Identity;
using HawalekNow.Infrastructure.Shared.Messaging;
using HawalekNow.Infrastructure.Shared.Persistence;
using HawalekNow.Infrastructure.Shared.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace HawalekNow.IntegrationTests.Fixtures.StorePersistence;

internal sealed class FailAfterLogoSaved : SaveChangesInterceptor
{
    private bool armed = true;
    public string? NewKey { get; private set; }
    public bool SawReferenceAndAuditAndIntent { get; private set; }

    public override async ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
    {
        if (armed && eventData.Context is HawalekDbContext context && context.ChangeTracker.Entries<Store>().SingleOrDefault()?.Entity is { LogoKey: not null } store)
        {
            armed = false;
            NewKey = store.LogoKey;
            SawReferenceAndAuditAndIntent = context.Database.CurrentTransaction is not null && await context.Set<Store>().AsNoTracking().AnyAsync(value => value.Id == store.Id && value.LogoKey == NewKey, cancellationToken) && await context.Set<AuditEntry>().AnyAsync(value => value.TargetId == store.Id && value.Operation == "Store.ChangeLogo", cancellationToken) && await context.Set<OutboxMessage>().AnyAsync(value => value.Kind == LogoDeleteHandler.KindName, cancellationToken);
            throw new IOException("test-only SQL save failure");
        }

        return result;
    }
}
