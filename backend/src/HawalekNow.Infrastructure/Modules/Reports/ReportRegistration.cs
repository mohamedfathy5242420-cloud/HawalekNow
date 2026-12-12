using HawalekNow.Application.Modules.Reports.Abstractions;
using HawalekNow.Application.Shared.Storage;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.Infrastructure.Modules.Reports;

public static class ReportRegistration
{
    public static IServiceCollection AddReports(this IServiceCollection services) => services
        .AddScoped<IReportService, ReportService>()
        .AddScoped<IReportReviewService, ReportReviewService>()
        .AddScoped<IStoredImageReferences, ReportAttachmentReferences>();
}
