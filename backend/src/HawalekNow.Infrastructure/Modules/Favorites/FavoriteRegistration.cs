using HawalekNow.Application.Modules.Favorites.Abstractions;
using HawalekNow.Application.Modules.Favorites.Contracts;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.Infrastructure.Modules.Favorites;

public static class FavoriteRegistration
{
    public static IServiceCollection AddFavorites(this IServiceCollection services) => services
        .AddScoped<IFavoriteService, FavoriteService>()
        .AddScoped<IFavoriteCounts, FavoriteCounts>();
}
