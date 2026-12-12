using HawalekNow.Application.Modules.Favorites.Abstractions;
using HawalekNow.IntegrationTests.Fixtures.FoundationFavoritePorts;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.IntegrationTests;

public static class FoundationFavoritePorts
{
    public static IServiceCollection AddFoundationFavoritePorts(this IServiceCollection services) => services.AddScoped<IFavoriteService, UnusedFavorites>();
}
