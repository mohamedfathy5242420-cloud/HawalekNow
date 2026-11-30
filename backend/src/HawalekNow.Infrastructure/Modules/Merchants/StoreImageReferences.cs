using HawalekNow.Application.Shared.Storage;
using HawalekNow.Domain.Modules.Merchants;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Modules.Merchants;

public sealed class StoreImageReferences(HawalekDbContext context) : IStoredImageReferences
{
    public Task<bool> ContainsAsync(string key, CancellationToken cancellationToken) =>
        context.Set<Store>().IgnoreQueryFilters().AsNoTracking().AnyAsync(value => value.LogoKey == key, cancellationToken);
}
