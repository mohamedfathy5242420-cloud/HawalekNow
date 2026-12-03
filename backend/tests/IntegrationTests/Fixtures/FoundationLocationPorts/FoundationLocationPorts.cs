using HawalekNow.Application.Modules.Locations.Abstractions;
using HawalekNow.Application.Modules.Locations.Models;
using HawalekNow.Application.Shared.Results;
using Microsoft.Extensions.DependencyInjection;
using UnusedAdministration = HawalekNow.IntegrationTests.Fixtures.FoundationLocationPorts.UnusedAdministration;
using UnusedQueries = HawalekNow.IntegrationTests.Fixtures.FoundationLocationPorts.UnusedQueries;

namespace HawalekNow.IntegrationTests;

public static class FoundationLocationPorts
{
    public static IServiceCollection AddFoundationLocationPorts(this IServiceCollection services) => services.AddScoped<ILocationAdministration, UnusedAdministration>().AddScoped<ILocationQueries, UnusedQueries>();
    internal static InvalidOperationException Unused() => new("An isolated foundation test invoked a business port.");
}
