using HawalekNow.Application.Modules.Merchants.Abstractions;
using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using Microsoft.Extensions.DependencyInjection;
using UnusedAdministration = HawalekNow.IntegrationTests.Fixtures.FoundationMerchantPorts.UnusedAdministration;
using UnusedActivityChanges = HawalekNow.IntegrationTests.Fixtures.FoundationMerchantPorts.UnusedActivityChanges;
using UnusedBranches = HawalekNow.IntegrationTests.Fixtures.FoundationMerchantPorts.UnusedBranches;
using UnusedStore = HawalekNow.IntegrationTests.Fixtures.FoundationMerchantPorts.UnusedStore;
using UnusedReview = HawalekNow.IntegrationTests.Fixtures.FoundationMerchantPorts.UnusedReview;
using UnusedStoreDirectory = HawalekNow.IntegrationTests.Fixtures.FoundationMerchantPorts.UnusedStoreDirectory;

namespace HawalekNow.IntegrationTests;
// Technical pipeline/error/logger hosts validate all handlers without SQL or business endpoints.
// Merchant business tests boot Program with the real SQL implementation instead.
public static class FoundationMerchantPorts
{
    public static IServiceCollection AddFoundationMerchantPorts(this IServiceCollection services) => services.AddScoped<IMerchantReviewService, UnusedReview>().AddScoped<IStoreService, UnusedStore>().AddScoped<IBranchService, UnusedBranches>().AddScoped<IActivityChangeService, UnusedActivityChanges>().AddScoped<IStoreAdministration, UnusedAdministration>().AddScoped<IPublicStoreDirectory, UnusedStoreDirectory>();
    internal static InvalidOperationException Unused() => new("An isolated foundation test invoked a business port.");
}
