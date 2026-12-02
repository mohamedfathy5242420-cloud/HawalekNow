using System.Net;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Modules.Merchants;
using HawalekNow.Domain.Shared.Auditing;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace HawalekNow.IntegrationTests.Fixtures.ProductActivityIntegration;

internal sealed class ConcurrentProductWrite(SqlDatabase database, Guid productId) : SaveChangesInterceptor
{
    public bool Wrote { get; private set; }

    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        if (Wrote || !eventData.Context!.ChangeTracker.Entries<Product>().Any(value => value.Entity.Id == productId && value.Entity.Status == ProductStatus.Draft))
            return result;
        await using var competing = database.CreateContext();
        await competing.Database.ExecuteSqlInterpolatedAsync($"UPDATE catalog.Products SET Name=N'concurrent writer' WHERE Id={productId}", cancellationToken);
        Wrote = true;
        return result;
    }
}
