using HawalekNow.Domain.Modules.Search;
using HawalekNow.Infrastructure.Shared.Auditing;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Modules.Search;

public sealed class SearchAuditChanges : IAuditChangeSource
{
    public IEnumerable<AuditChange> Capture(DbContext context) =>
        AuditSnapshots.Capture<SearchSettings>(context, "SearchSettings", "Id", "ShowUnavailable")
            .Concat(AuditSnapshots.Capture<SynonymGroup>(context, "SynonymGroup", "Id", "NameAr", "NameEn"))
            .Concat(AuditSnapshots.Capture<SynonymTerm>(context, "SynonymGroup", "GroupId", "Original"));
}
