using System.Net;
using Hangfire;
using Hangfire.States;
using HawalekNow.Api.Modules.Identity;
using HawalekNow.Application.Modules.Identity.Abstractions;
using HawalekNow.Application.Modules.Merchants.Contracts;
using HawalekNow.Domain.Modules.Identity;
using HawalekNow.Domain.Modules.Merchants;
using HawalekNow.Infrastructure.Modules.Identity;
using HawalekNow.Infrastructure.Modules.Merchants;
using HawalekNow.Infrastructure.Shared.Messaging;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace HawalekNow.IntegrationTests.Fixtures.AccountLifecycle;

internal sealed class RejectDeletionSave : SaveChangesInterceptor
{
    public bool SawRevocationInsideTransaction { get; private set; }

    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        var context = eventData.Context!;
        if (context.ChangeTracker.Entries<AccountDeletionAudit>().Any(value => value.State == EntityState.Added && value.Entity.Kind == AccountDeletionEvent.Requested))
        {
            SawRevocationInsideTransaction = await context.Set<AccountSession>().AsNoTracking().AnyAsync(value => value.RevokedAt != null, cancellationToken);
            throw new InvalidOperationException("test-only-sensitive-delete-failure");
        }

        return result;
    }
}
