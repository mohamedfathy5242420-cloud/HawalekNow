using HawalekNow.Application.Modules.Search.Abstractions;
using HawalekNow.Application.Modules.Search.Models;
using HawalekNow.Application.Shared.Results;
using Microsoft.Extensions.DependencyInjection;
using Unused = HawalekNow.IntegrationTests.Fixtures.FoundationSearchPorts.Unused;
using UnusedSearch = HawalekNow.IntegrationTests.Fixtures.FoundationSearchPorts.UnusedSearch;
using UnusedSettings = HawalekNow.IntegrationTests.Fixtures.FoundationSearchPorts.UnusedSettings;

namespace HawalekNow.IntegrationTests;

public static class FoundationSearchPorts
{
    public static IServiceCollection AddFoundationSearchPorts(this IServiceCollection services) => services
        .AddScoped<ISynonymAdministration, Unused>()
        .AddScoped<ISearchService, UnusedSearch>()
        .AddScoped<ISearchSettingsService, UnusedSettings>();
}
