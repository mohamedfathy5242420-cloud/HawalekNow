using HawalekNow.Domain.Modules.Reports;
using HawalekNow.Infrastructure.Shared.Auditing;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Modules.Reports;

public sealed class ReportAuditChanges : IAuditChangeSource
{
    public IEnumerable<AuditChange> Capture(DbContext context) => AuditSnapshots.Capture<Report>(context, "Report", "Id", "Status");
}
