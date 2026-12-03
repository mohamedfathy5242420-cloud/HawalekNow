using System.Net;
using System.Net.Http.Json;
using HawalekNow.Application.Modules.Merchants;
using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Domain.Modules.Identity;
using HawalekNow.Domain.Modules.Merchants;
using HawalekNow.Domain.Shared.Auditing;
using HawalekNow.Infrastructure.Shared.Persistence;
using HawalekNow.Infrastructure.Shared.Storage;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace HawalekNow.IntegrationTests.Fixtures.BranchHours;

internal sealed class FailAfterHoursSaved(Guid id) : SaveChangesInterceptor
{
    public bool SawBothInsideTransaction { get; private set; }

    public override async ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
    {
        if (eventData.Context is HawalekDbContext context)
        {
            var stored = await context.Set<MerchantBranch>().AsNoTracking().SingleAsync(value => value.Id == id, cancellationToken);
            SawBothInsideTransaction = context.Database.CurrentTransaction is not null && stored.Hours.At(DateTimeOffset.UtcNow).OpenNow && await context.Set<AuditEntry>().AnyAsync(value => value.TargetId == id && value.Operation == "Branch.Edit", cancellationToken);
            throw new IOException("test-only hours failure after SQL Save");
        }

        return result;
    }
}
