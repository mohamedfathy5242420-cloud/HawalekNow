using System.Threading.RateLimiting;

namespace HawalekNow.Api.Shared.Security;

public static class SearchRateLimits
{
    public const string Discovery = "search-discovery";

    public static IServiceCollection AddSearchRateLimits(this IServiceCollection services)
    {
        services.AddRateLimiter(options => options.AddPolicy(Discovery, context => RateLimitPartition.GetFixedWindowLimiter(
            context.Connection.RemoteIpAddress?.MapToIPv6().ToString() ?? "unknown-peer", _ => new FixedWindowRateLimiterOptions
            { PermitLimit = 120, Window = TimeSpan.FromMinutes(1), QueueLimit = 0, AutoReplenishment = true })));
        return services;
    }
}
