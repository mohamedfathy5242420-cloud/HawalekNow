using HawalekNow.Application.Modules.Identity.Contracts;
using Microsoft.AspNetCore.Authorization;

namespace HawalekNow.Api.Modules.Identity;

public static class AccountPolicies
{
    public static IServiceCollection AddAccountPolicies(this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            options.AddPolicy(IdentityPolicies.AdminOnly, policy => policy.RequireAuthenticatedUser().RequireClaim("account_type", "Admin").RequireClaim("email_confirmed", "true"));
            options.AddPolicy(IdentityPolicies.ActiveCustomer, policy => policy.RequireAuthenticatedUser().RequireClaim("account_type", "Customer"));
            options.AddPolicy(IdentityPolicies.VerifiedCustomer, policy => policy.RequireAuthenticatedUser().RequireClaim("account_type", "Customer").RequireClaim("email_confirmed", "true"));
            options.AddPolicy(IdentityPolicies.VerifiedMerchantSetup, policy => policy.RequireAuthenticatedUser().RequireClaim("account_type", "Merchant").RequireClaim("email_confirmed", "true").AddRequirements(new MerchantRequirement(false)));
            options.AddPolicy(IdentityPolicies.ApprovedMerchant, policy => policy.RequireAuthenticatedUser().RequireClaim("account_type", "Merchant").RequireClaim("email_confirmed", "true").AddRequirements(new MerchantRequirement(true)));
        });
        services.AddScoped<IAuthorizationHandler, MerchantAuthorizationHandler>();
        return services;
    }
}

public sealed record MerchantRequirement(bool ApprovedOnly) : IAuthorizationRequirement;
