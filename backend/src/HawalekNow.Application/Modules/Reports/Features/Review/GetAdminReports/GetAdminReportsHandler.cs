using MediatR;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Application.Modules.Reports.Abstractions;
using HawalekNow.Application.Modules.Reports.Models;
using HawalekNow.Application.Modules.Reports.Validation;
using HawalekNow.Domain.Modules.Reports;

namespace HawalekNow.Application.Modules.Reports.Features.Review.GetAdminReports;

public sealed class GetAdminReportsHandler(IReportReviewService service) : IRequestHandler<GetAdminReportsQuery, Result<ReportPage>>
{
    public Task<Result<ReportPage>> Handle(GetAdminReportsQuery request, CancellationToken cancellationToken) =>
        service.ListAsync(request.ActorId, request.Page, request.PageSize, cancellationToken);
}
