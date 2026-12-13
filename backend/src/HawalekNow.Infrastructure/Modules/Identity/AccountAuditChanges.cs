using HawalekNow.Infrastructure.Shared.Auditing;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Modules.Identity;

public sealed class AccountAuditChanges : IAuditChangeSource
{
    public IEnumerable<AuditChange> Capture(DbContext context) =>
        AuditSnapshots.Capture<ApplicationUser>(context, "Account", "Id", "AccountType", "AccessStatus", "EmailConfirmed");
}
