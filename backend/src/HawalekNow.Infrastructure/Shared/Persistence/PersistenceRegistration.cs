using HawalekNow.Application.Shared.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using HawalekNow.Infrastructure.Shared.Messaging;
using HawalekNow.Infrastructure.Shared.Auditing;
using HawalekNow.Application.Shared.Auditing;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace HawalekNow.Infrastructure.Shared.Persistence;

public static class PersistenceRegistration
{
    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddAudit();
        services.AddDbContext<HawalekDbContext>((provider, options) =>
        {
            if (provider.GetService<ChangeOutboxInterceptor>() is { } interceptor)
                options.AddInterceptors(interceptor);
            options.AddInterceptors(provider.GetRequiredService<AuditInterceptor>());
            options.UseSqlServer(
            configuration.GetConnectionString("Application") ?? throw new InvalidOperationException("Configure the application database."),
            sql => sql.UseNetTopologySuite().MigrationsHistoryTable("__EFMigrationsHistory", "operations"));
        });
        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<HawalekDbContext>());
        return services;
    }

    public static IServiceCollection AddPersistence(this IServiceCollection services, string connectionString)
    {
        services.AddAudit();
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        services.AddDbContext<HawalekDbContext>((provider, options) =>
        {
            if (provider.GetService<ChangeOutboxInterceptor>() is { } interceptor)
                options.AddInterceptors(interceptor);
            options.AddInterceptors(provider.GetRequiredService<AuditInterceptor>());
            options.UseSqlServer(connectionString,
                sql => sql.UseNetTopologySuite().MigrationsHistoryTable("__EFMigrationsHistory", "operations"));
        });
        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<HawalekDbContext>());
        return services;
    }

    private static void AddAudit(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.TryAddScoped<AuditContext>();
        services.TryAddScoped<AuditService>();
        services.TryAddScoped<AuditInterceptor>();
    }
}
