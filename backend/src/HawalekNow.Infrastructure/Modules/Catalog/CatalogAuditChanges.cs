using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Infrastructure.Shared.Auditing;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Modules.Catalog;

public sealed class CatalogAuditChanges : IAuditChangeSource
{
    public IEnumerable<AuditChange> Capture(DbContext context) =>
        AuditSnapshots.Capture<Activity>(context, "Activity", "Id", "NameAr", "NameEn", "IsActive")
            .Concat(AuditSnapshots.Capture<Category>(context, "Category", "Id", "NameAr", "NameEn", "IsActive", "ActivityId", "ParentId"))
            .Concat(AuditSnapshots.Capture<Product>(context, "Product", "Id", "Name", "Details", "CategoryId", "Status", "IsHidden", "DeletedAt"))
            .Concat(AuditSnapshots.Capture<ProductListing>(context, "Product", "ProductId", "BranchId", "Price", "Availability"))
            .Concat(AuditSnapshots.Capture<ProductImage>(context, "Product", "ProductId", "Position", "IsPrimary", "DisplayWidth", "DisplayHeight"));
}
