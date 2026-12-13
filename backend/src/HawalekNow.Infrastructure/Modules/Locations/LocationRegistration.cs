using HawalekNow.Application.Modules.Locations;
using HawalekNow.Application.Modules.Locations.Abstractions;
using HawalekNow.Application.Modules.Locations.Contracts;
using HawalekNow.Infrastructure.Shared.Caching;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.Infrastructure.Modules.Locations;

public static class LocationRegistration
{
    public static IServiceCollection AddLocationsReferenceData(this IServiceCollection services)
    {
        services.AddScoped<LocationStateLock>();
        services.AddScoped<ILocationSearchSource, LocationSearchSource>();
        services.AddScoped<ILocationAdministration, LocationAdministration>();
        services.AddSingleton<HawalekNow.Infrastructure.Shared.Auditing.IAuditChangeSource, LocationAuditChanges>();
        services.AddScoped<LocationQueries>();
        services.AddScoped<ILocationQueries, CachedLocationQueries>();
        services.AddReferenceOptionsCache();
        services.AddSingleton<IReferenceSeedSource, EmbeddedReferenceSeedSource>();
        services.AddScoped<IReferenceDataSeeder, ReferenceDataSeeder>();
        services.AddScoped<IAdministrativeDirectory, AdministrativeDirectory>();
        return services;
    }
}
