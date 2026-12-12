using HawalekNow.Application.Modules.Reports.Abstractions;
using HawalekNow.IntegrationTests.Fixtures.FoundationReportPorts;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.IntegrationTests;

public static class FoundationReportPorts
{
    public static IServiceCollection AddFoundationReportPorts(this IServiceCollection services) => services.AddScoped<IReportService, UnusedReports>().AddScoped<IReportReviewService, UnusedReportReview>();
}
