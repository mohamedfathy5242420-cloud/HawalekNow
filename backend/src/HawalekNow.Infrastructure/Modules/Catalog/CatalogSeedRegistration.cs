using HawalekNow.Application.Modules.Catalog.Contracts;
using HawalekNow.Infrastructure.Shared.Auditing;
using HawalekNow.Infrastructure.Shared.Caching;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.Infrastructure.Modules.Catalog;

public static class CatalogSeedRegistration
{
    public static IServiceCollection AddCatalogSeedData(this IServiceCollection services) => services
        .AddScoped<CatalogTreeLock>()
        .AddScoped<IInitialActivities, InitialActivities>()
        .AddSingleton<IAuditChangeSource, CatalogAuditChanges>()
        .AddReferenceOptionsCache();
}
