using HawalekNow.Application.Shared.Storage;
using HawalekNow.Infrastructure.Modules.Catalog;
using HawalekNow.Infrastructure.Modules.Identity;
using HawalekNow.Infrastructure.Modules.Merchants;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace HawalekNow.IntegrationTests;

public abstract class ProductAdministrationFixture : ProductTrashFixture
{
    protected ProductAdministration Administration(HawalekDbContext context, IFileStorage? files = null) => new(context,
        ProductPublicationTestData.Service(context, Clock), ProductImageTestData.Service(Database, context, files ?? Files, Clock), Lifecycle(context),
        new StoreContentAccess(context, new MerchantStoreAccess(context, new AccountAccess(context, new IdentityStateLock(context)))),
        new AccountAccess(context, new IdentityStateLock(context)), Clock);
    protected HawalekDbContext Context(IInterceptor interceptor) => new(new DbContextOptionsBuilder<HawalekDbContext>()
        .UseSqlServer(Database.ConnectionString, sql => sql.UseNetTopologySuite()).AddInterceptors(interceptor).Options);
}
