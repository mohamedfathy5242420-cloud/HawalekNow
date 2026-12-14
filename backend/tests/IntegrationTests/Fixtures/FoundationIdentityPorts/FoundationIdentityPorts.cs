using HawalekNow.Application.Modules.Identity.Abstractions;
using HawalekNow.Application.Modules.Identity.Models;
using HawalekNow.Application.Shared.Results;
using Microsoft.Extensions.DependencyInjection;
using UnusedLifecycle = HawalekNow.IntegrationTests.Fixtures.FoundationIdentityPorts.UnusedLifecycle;
using UnusedPasswordRecovery = HawalekNow.IntegrationTests.Fixtures.FoundationIdentityPorts.UnusedPasswordRecovery;
using UnusedSessionManagement = HawalekNow.IntegrationTests.Fixtures.FoundationIdentityPorts.UnusedSessionManagement;
using UnusedQueries = HawalekNow.IntegrationTests.Fixtures.FoundationIdentityPorts.UnusedQueries;
using UnusedSessions = HawalekNow.IntegrationTests.Fixtures.FoundationIdentityPorts.UnusedSessions;
using UnusedEmail = HawalekNow.IntegrationTests.Fixtures.FoundationIdentityPorts.UnusedEmail;
using UnusedRegistration = HawalekNow.IntegrationTests.Fixtures.FoundationIdentityPorts.UnusedRegistration;
using UnusedAdminOperations = HawalekNow.IntegrationTests.Fixtures.FoundationIdentityPorts.UnusedAdminOperations;

namespace HawalekNow.IntegrationTests;
// The original isolated pipeline/error hosts validate all handler registrations without running business use cases.
// Real identity HTTP tests boot Program with its actual SQL implementations instead.
public static class FoundationIdentityPorts
{
    public static IServiceCollection AddFoundationIdentityPorts(this IServiceCollection services) => services
        .AddScoped<IAccountRegistration, UnusedRegistration>()
        .AddScoped<IEmailConfirmation, UnusedEmail>()
        .AddScoped<IAccountSessions, UnusedSessions>()
        .AddScoped<IIdentityAccountQueries, UnusedQueries>()
        .AddScoped<IPasswordRecovery, UnusedPasswordRecovery>()
        .AddScoped<IAccountSessionManagement, UnusedSessionManagement>()
        .AddScoped<IAccountLifecycle, UnusedLifecycle>()
        .AddScoped<IAdminOperations, UnusedAdminOperations>()
        .AddFoundationCatalogPorts()
        .AddFoundationLocationPorts()
        .AddFoundationSearchPorts()
        .AddFoundationMerchantPorts()
        .AddFoundationFavoritePorts()
        .AddFoundationReportPorts()
        .AddFoundationAnalyticsPorts();
}
