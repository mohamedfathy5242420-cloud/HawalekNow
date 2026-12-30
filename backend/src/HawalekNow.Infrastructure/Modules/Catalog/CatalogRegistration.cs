using HawalekNow.Application.Modules.Catalog.Abstractions;
using HawalekNow.Application.Modules.Catalog.Contracts;
using HawalekNow.Application.Shared.Messaging;
using HawalekNow.Application.Shared.Storage;
using HawalekNow.Infrastructure.Shared.Caching;
using HawalekNow.Infrastructure.Shared.Messaging;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.Infrastructure.Modules.Catalog;

public static class CatalogRegistration
{
    public static IServiceCollection AddCatalogReferenceData(this IServiceCollection services)
    {
        services.AddScoped<CatalogTreeLock>();
        services.AddSingleton<HawalekNow.Infrastructure.Shared.Auditing.IAuditChangeSource, CatalogAuditChanges>();
        services.AddScoped<IProductInteractions, ProductInteractions>();
        services.AddScoped<ICatalogAnalyticsSource, CatalogAnalyticsSource>();
        services.AddScoped<ICatalogSearchSource, CatalogSearchSource>();
        services.AddSingleton<HawalekNow.Infrastructure.Shared.Messaging.IOutboxChangeSource, CatalogSearchChanges>();
        services.AddScoped<ICatalogAdministration, CatalogAdministration>();
        services.AddScoped<CatalogQueries>();
        services.AddScoped<ICatalogQueries, CachedCatalogQueries>();
        services.AddReferenceOptionsCache();
        services.AddScoped<IInitialActivities, InitialActivities>();
        services.AddScoped<IActivityDirectory, ActivityDirectory>();
        services.AddScoped<ProductService>().AddScoped<IProductService>(provider => provider.GetRequiredService<ProductService>());
        services.AddScoped<IPublicProductDirectory, PublicProductDirectory>();
        services.AddScoped<IStoredImageReferences, ProductImageReferences>();
        services.AddScoped<ProductImageService>().AddScoped<IProductImageService>(provider => provider.GetRequiredService<ProductImageService>());
        services.AddScoped<ProductLifecycleService>().AddScoped<IProductLifecycleService>(provider => provider.GetRequiredService<ProductLifecycleService>());
        services.AddScoped<IProductAdministration, ProductAdministration>();
        services.AddScoped<ProductPurgeJob>().AddOutboxHandler<ProductDeletionScheduleHandler>(ProductDeletionScheduleHandler.KindName);
        services.AddScoped<IProductAccountFiles, ProductAccountFiles>();
        services.AddScoped<IProductActivityChanges, ProductActivityChanges>();
        return services;
    }
}
