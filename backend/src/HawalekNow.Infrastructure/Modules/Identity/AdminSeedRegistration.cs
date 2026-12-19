using HawalekNow.Infrastructure.Shared.Auditing;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.Infrastructure.Modules.Identity;

public static class AdminSeedRegistration
{
    public static IServiceCollection AddAdminSeed(this IServiceCollection services) => services
        .AddIdentityUserStore()
        .AddSingleton<IdentifierDigests>()
        .AddSingleton<IAuditChangeSource, AccountAuditChanges>()
        .AddScoped<AdminSeeder>();
}
