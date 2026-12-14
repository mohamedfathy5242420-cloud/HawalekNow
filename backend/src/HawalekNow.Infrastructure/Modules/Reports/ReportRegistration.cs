using HawalekNow.Application.Modules.Reports.Abstractions;
using HawalekNow.Application.Modules.Reports.Contracts;
using HawalekNow.Application.Shared.Storage;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.Infrastructure.Modules.Reports;

public static class ReportRegistration
{
    public static IServiceCollection AddReports(this IServiceCollection services) => services
        .AddSingleton<HawalekNow.Infrastructure.Shared.Auditing.IAuditChangeSource, ReportAuditChanges>()
        .AddScoped<IReportService, ReportService>()
        .AddScoped<IReportReviewService, ReportReviewService>()
        .AddScoped<IReportOperations, ReportOperations>()
        .AddScoped<IStoredImageReferences, ReportAttachmentReferences>();
}
