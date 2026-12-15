using HawalekNow.Application.Shared.Auditing;
using HawalekNow.Infrastructure.Modules.Catalog;
using HawalekNow.Infrastructure.Shared.Auditing;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.IntegrationTests.Fixtures.Auditing;

public static class AuditTestData
{
    public static HawalekDbContext Context(SqlDatabase database, Guid actorId)
    {
        var actor = new AuditContext();
        actor.InitializeAdmin(actorId);
        var service = new AuditService([new CatalogAuditChanges()], actor, TimeProvider.System);
        return new(new DbContextOptionsBuilder<HawalekDbContext>()
            .UseSqlServer(database.ConnectionString, sql => sql.UseNetTopologySuite().MigrationsHistoryTable("__EFMigrationsHistory", "operations"))
            .AddInterceptors(new AuditInterceptor(service)).Options);
    }
}
