using HawalekNow.Application.Shared.Storage;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Modules.Catalog;

public sealed class ProductImageReferences(HawalekDbContext context) : IStoredImageReferences
{
    public Task<bool> ContainsAsync(string key, CancellationToken cancellationToken) =>
        context.Set<ProductImage>().IgnoreQueryFilters().AsNoTracking().AnyAsync(value => value.DisplayKey == key || value.ThumbnailKey == key, cancellationToken);
}
