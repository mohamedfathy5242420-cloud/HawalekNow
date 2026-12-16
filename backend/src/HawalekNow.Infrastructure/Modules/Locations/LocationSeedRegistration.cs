using HawalekNow.Application.Modules.Locations;
using HawalekNow.Infrastructure.Shared.Auditing;
using HawalekNow.Infrastructure.Shared.Caching;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.Infrastructure.Modules.Locations;

public static class LocationSeedRegistration
{
    public static IServiceCollection AddLocationsSeedData(this IServiceCollection services) => services
        .AddScoped<LocationStateLock>()
        .AddSingleton<IReferenceSeedSource, EmbeddedReferenceSeedSource>()
        .AddScoped<IReferenceDataSeeder, ReferenceDataSeeder>()
        .AddSingleton<IAuditChangeSource, LocationAuditChanges>()
        .AddReferenceOptionsCache();
}
