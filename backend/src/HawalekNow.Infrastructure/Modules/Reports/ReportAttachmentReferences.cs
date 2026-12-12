using HawalekNow.Application.Shared.Storage;
using HawalekNow.Domain.Modules.Reports;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Modules.Reports;

public sealed class ReportAttachmentReferences(HawalekDbContext context) : IStoredImageReferences
{
    public Task<bool> ContainsAsync(string key, CancellationToken cancellationToken) =>
        context.Set<Report>().IgnoreQueryFilters().AsNoTracking().AnyAsync(value => value.ImageKey == key, cancellationToken);
}
