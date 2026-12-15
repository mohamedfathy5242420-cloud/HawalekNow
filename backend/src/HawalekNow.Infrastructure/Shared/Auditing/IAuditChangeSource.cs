using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Shared.Auditing;

public interface IAuditChangeSource
{
    IEnumerable<AuditChange> Capture(DbContext context);
}
