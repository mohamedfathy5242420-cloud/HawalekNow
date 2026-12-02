using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Domain.Modules.Identity;
using HawalekNow.Domain.Modules.Merchants;
using HawalekNow.Domain.Shared.Auditing;
using HawalekNow.Infrastructure.Modules.Identity;
using HawalekNow.Infrastructure.Shared.Persistence;
using HawalekNow.Infrastructure.Shared.Storage;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace HawalekNow.IntegrationTests.Fixtures.StoreAdministrationPersistence;

internal sealed class FailAfterAdminSaved(Guid id, string operation) : SaveChangesInterceptor
{
    public bool SawBothInsideTransaction { get; private set; }

    public override async ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
    {
        if (eventData.Context is HawalekDbContext context)
        {
            var changed = operation == "Branch.AdminEdit" ? await context.Set<MerchantBranch>().AsNoTracking().AnyAsync(value => value.Id == id && value.Name == "Admin corrected", cancellationToken) : await context.Set<Store>().AsNoTracking().AnyAsync(value => value.Id == id && (operation == "Store.Hide" ? value.IsHidden : value.Name == "Admin edit"), cancellationToken);
            SawBothInsideTransaction = context.Database.CurrentTransaction is not null && changed && await context.Set<AuditEntry>().AnyAsync(value => value.TargetId == id && value.Operation == operation, cancellationToken);
            throw new IOException("test-only failure after actual administrative Save");
        }

        return result;
    }
}
