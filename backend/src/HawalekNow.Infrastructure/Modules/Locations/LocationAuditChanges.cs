using HawalekNow.Domain.Modules.Locations;
using HawalekNow.Infrastructure.Shared.Auditing;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Modules.Locations;

public sealed class LocationAuditChanges : IAuditChangeSource
{
    public IEnumerable<AuditChange> Capture(DbContext context) =>
        AuditSnapshots.Capture<Governorate>(context, "Governorate", "Id", "NameAr", "NameEn", "IsActive")
            .Concat(AuditSnapshots.Capture<City>(context, "City", "Id", "NameAr", "NameEn", "IsActive", "GovernorateId"))
            .Concat(AuditSnapshots.Capture<Area>(context, "Area", "Id", "NameAr", "NameEn", "IsActive", "GovernorateId", "CityId"));
}
