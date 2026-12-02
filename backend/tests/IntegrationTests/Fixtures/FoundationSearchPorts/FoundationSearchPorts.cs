using HawalekNow.Application.Modules.Search.Abstractions;
using HawalekNow.Application.Modules.Search.Models;
using HawalekNow.Application.Shared.Results;
using Microsoft.Extensions.DependencyInjection;
using Unused = HawalekNow.IntegrationTests.Fixtures.FoundationSearchPorts.Unused;

namespace HawalekNow.IntegrationTests;

public static class FoundationSearchPorts
{
    public static IServiceCollection AddFoundationSearchPorts(this IServiceCollection services) => services.AddScoped<ISynonymAdministration, Unused>();
}
