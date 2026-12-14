using HawalekNow.Application.Modules.Identity.Abstractions;
using HawalekNow.Application.Modules.Identity.Contracts;
using HawalekNow.Application.Shared.Messaging;
using HawalekNow.Infrastructure.Shared.Persistence;
using HawalekNow.Infrastructure.Shared.Messaging;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace HawalekNow.Infrastructure.Modules.Identity;

public static class IdentityPersistenceRegistration
{
    public static IServiceCollection AddIdentityPersistence(this IServiceCollection services)
    {
        services.AddScoped<IAccountSearchAccess, AccountSearchAccess>();
        services.AddSingleton<HawalekNow.Infrastructure.Shared.Auditing.IAuditChangeSource, AccountAuditChanges>();
        services.AddSingleton<HawalekNow.Infrastructure.Shared.Messaging.IOutboxChangeSource, AccountSearchChanges>();
        services.AddIdentityCore<ApplicationUser>(options =>
        {
            options.User.RequireUniqueEmail = false; // The custom validator and SQL enforce uniqueness inside AccountType.
            options.Password.RequiredLength = 15;
            options.Password.RequireDigit = false;
            options.Password.RequireLowercase = false;
            options.Password.RequireUppercase = false;
            options.Password.RequireNonAlphanumeric = false;
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
        }).AddUserStore<UserOnlyStore<ApplicationUser, HawalekDbContext, Guid>>();
        services.RemoveAll<IUserValidator<ApplicationUser>>();
        services.AddScoped<IUserValidator<ApplicationUser>, TypeScopedUserValidator>();
        services.AddScoped<AdminSeeder>();
        services.AddSingleton<IdentifierDigests>();
        services.AddScoped<IdentifierLocks>();
        services.AddSingleton<OtpProtection>();
        services.AddSingleton<SessionTokens>();
        services.AddSingleton<LoginTiming>();
        services.AddScoped<IAccountSessions, AccountSessions>();
        services.AddScoped<AccountAvailability>();
        services.AddScoped<AccountSessionManagement>();
        services.AddScoped<IAccountSessionManagement>(provider => provider.GetRequiredService<AccountSessionManagement>());
        services.AddScoped<IPasswordRecovery, PasswordRecovery>();
        services.AddScoped<IAccountLifecycle, AccountLifecycle>();
        services.AddScoped<AccountPurgeJob>();
        services.AddOutboxHandler<DeletionScheduleHandler>(DeletionScheduleHandler.MessageKind);
        services.AddScoped<IIdentityAccountQueries, IdentityAccountQueries>();
        services.AddScoped<IdentityStateLock>();
        services.AddScoped<IAccountAccess, AccountAccess>();
        services.AddScoped<IAdminOperations, AdminOperations>();
        services.AddScoped<EmailConfirmationService>();
        services.AddScoped<IEmailConfirmation>(provider => provider.GetRequiredService<EmailConfirmationService>());
        services.AddScoped<IIdentityEmailTransport, MailpitEmailTransport>();
        services.AddOutboxHandler<EmailOtpHandler>(EmailOtpHandler.MessageKind, supportsRecovery: true);
        services.AddScoped<IAccountRegistration, AccountRegistration>();
        services.TryAddSingleton(TimeProvider.System);
        services.AddHostedService<IdentityConfigurationValidation>();
        services.RemoveAll<IPasswordValidator<ApplicationUser>>();
        services.AddScoped<IPasswordValidator<ApplicationUser>, AccountPasswordValidator>();
        return services;
    }
}
