using System.Data.Common;
using HawalekNow.Domain.Modules.Reports;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace HawalekNow.IntegrationTests.Fixtures.Reports;

public sealed class LoseReportCommitAcknowledgement : DbTransactionInterceptor
{
    public override Task TransactionCommittedAsync(DbTransaction transaction, TransactionEndEventData eventData,
        CancellationToken cancellationToken = default)
    {
        if (eventData.Context!.ChangeTracker.Entries<Report>().Any())
            throw new InvalidOperationException("Injected lost commit acknowledgement.");
        return Task.CompletedTask;
    }
}
