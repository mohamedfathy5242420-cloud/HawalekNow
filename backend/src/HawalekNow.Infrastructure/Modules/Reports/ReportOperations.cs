using HawalekNow.Application.Modules.Reports.Contracts;
using HawalekNow.Domain.Modules.Reports;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Modules.Reports;

public sealed class ReportOperations(HawalekDbContext context) : IReportOperations
{
    public async Task<IReadOnlyDictionary<string, long>> CountsAsync(CancellationToken cancellationToken)
    {
        var counts = await context.Set<Report>().AsNoTracking().GroupBy(value => value.Status)
            .Select(group => new { State = group.Key, Count = group.LongCount() }).ToArrayAsync(cancellationToken);
        return Enum.GetValues<ReportStatus>().ToDictionary(value => value.ToString(),
            value => counts.SingleOrDefault(count => count.State == value)?.Count ?? 0);
    }
}
