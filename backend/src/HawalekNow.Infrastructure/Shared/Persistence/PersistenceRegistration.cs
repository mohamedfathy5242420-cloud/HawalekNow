using HawalekNow.Application.Shared.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using HawalekNow.Infrastructure.Shared.Messaging;

namespace HawalekNow.Infrastructure.Shared.Persistence;

public static class PersistenceRegistration
{
    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<HawalekDbContext>((provider, options) =>
        {
            if (provider.GetService<ChangeOutboxInterceptor>() is { } interceptor)
                options.AddInterceptors(interceptor);
            options.UseSqlServer(
            configuration.GetConnectionString("Application") ?? throw new InvalidOperationException("Configure the application database."),
            sql => sql.UseNetTopologySuite().MigrationsHistoryTable("__EFMigrationsHistory", "operations"));
        });
        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<HawalekDbContext>());
        return services;
    }

    public static IServiceCollection AddPersistence(this IServiceCollection services, string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        services.AddDbContext<HawalekDbContext>((provider, options) =>
        {
            if (provider.GetService<ChangeOutboxInterceptor>() is { } interceptor)
                options.AddInterceptors(interceptor);
            options.UseSqlServer(connectionString,
                sql => sql.UseNetTopologySuite().MigrationsHistoryTable("__EFMigrationsHistory", "operations"));
        });
        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<HawalekDbContext>());
        return services;
    }
}
