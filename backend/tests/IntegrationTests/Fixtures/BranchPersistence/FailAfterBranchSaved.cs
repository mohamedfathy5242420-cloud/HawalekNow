using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Modules.Merchants.Validation;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Domain.Modules.Identity;
using HawalekNow.Domain.Modules.Locations;
using HawalekNow.Domain.Modules.Merchants;
using HawalekNow.Domain.Shared.Auditing;
using HawalekNow.Infrastructure.Shared.Persistence;
using HawalekNow.Infrastructure.Shared.Storage;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace HawalekNow.IntegrationTests.Fixtures.BranchPersistence;

internal sealed class FailAfterBranchSaved : SaveChangesInterceptor
{
    public Guid Id { get; private set; }
    public bool SawBothInsideTransaction { get; private set; }

    public override async ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
    {
        if (eventData.Context is HawalekDbContext context && context.ChangeTracker.Entries<MerchantBranch>().SingleOrDefault()?.Entity is { } branch)
        {
            Id = branch.Id;
            SawBothInsideTransaction = context.Database.CurrentTransaction is not null && await context.Set<MerchantBranch>().AsNoTracking().AnyAsync(value => value.Id == branch.Id, cancellationToken) && await context.Set<AuditEntry>().AnyAsync(value => value.TargetId == branch.Id && value.Operation == "Branch.Create", cancellationToken);
            throw new IOException("test-only branch save failure");
        }

        return result;
    }
}
