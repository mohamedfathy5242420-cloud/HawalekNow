using HawalekNow.Application.Modules.Catalog.Abstractions;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using Microsoft.Extensions.DependencyInjection;
using UnusedProductAdministration = HawalekNow.IntegrationTests.Fixtures.FoundationCatalogPorts.UnusedProductAdministration;
using UnusedLifecycle = HawalekNow.IntegrationTests.Fixtures.FoundationCatalogPorts.UnusedLifecycle;
using UnusedImages = HawalekNow.IntegrationTests.Fixtures.FoundationCatalogPorts.UnusedImages;
using UnusedProductDrafts = HawalekNow.IntegrationTests.Fixtures.FoundationCatalogPorts.UnusedProductDrafts;
using UnusedAdministration = HawalekNow.IntegrationTests.Fixtures.FoundationCatalogPorts.UnusedAdministration;
using UnusedQueries = HawalekNow.IntegrationTests.Fixtures.FoundationCatalogPorts.UnusedQueries;
using UnusedProductDirectory = HawalekNow.IntegrationTests.Fixtures.FoundationCatalogPorts.UnusedProductDirectory;

namespace HawalekNow.IntegrationTests;
// P01 pipeline/logger/error hosts validate DI without SQL or business endpoints.
// These ports must never be invoked; Catalog HTTP and concurrency tests use the real implementations.
public static class FoundationCatalogPorts
{
    public static IServiceCollection AddFoundationCatalogPorts(this IServiceCollection services) => services.AddScoped<ICatalogAdministration, UnusedAdministration>().AddScoped<ICatalogQueries, UnusedQueries>().AddScoped<IProductService, UnusedProductDrafts>().AddScoped<IProductImageService, UnusedImages>().AddScoped<IProductLifecycleService, UnusedLifecycle>().AddScoped<IProductAdministration, UnusedProductAdministration>().AddScoped<IPublicProductDirectory, UnusedProductDirectory>();
    internal static InvalidOperationException Unused() => new("An isolated foundation test invoked a business port.");
}
