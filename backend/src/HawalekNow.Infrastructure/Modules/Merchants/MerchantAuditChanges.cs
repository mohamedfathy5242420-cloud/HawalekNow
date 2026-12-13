using HawalekNow.Domain.Modules.Merchants;
using HawalekNow.Infrastructure.Shared.Auditing;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Modules.Merchants;

public sealed class MerchantAuditChanges : IAuditChangeSource
{
    public IEnumerable<AuditChange> Capture(DbContext context) =>
        AuditSnapshots.Capture<MerchantAccount>(context, "MerchantAccount", "Id", "Status")
            .Concat(AuditSnapshots.Capture<Store>(context, "Store", "Id", "Name", "ActivityId", "IsHidden", "IsSuspended", "Phone", "WhatsApp", "Facebook", "Instagram", "TikTok"))
            .Concat(AuditSnapshots.Capture<MerchantBranch>(context, "MerchantBranch", "Id", "Name", "Address", "Kind", "GovernorateId", "CityId", "AreaId", "PublicFixedAddressConfirmed", "Phone", "WhatsApp"))
            .Concat(MerchantAuditDetails.Capture(context));
}
