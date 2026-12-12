using MediatR;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Application.Modules.Reports.Abstractions;
using HawalekNow.Application.Modules.Reports.Models;
using HawalekNow.Application.Modules.Reports.Validation;
using HawalekNow.Domain.Modules.Reports;

namespace HawalekNow.Application.Modules.Reports.Features.Review.GetAdminReport;

public sealed class GetAdminReportHandler(IReportReviewService service) : IRequestHandler<GetAdminReportQuery, Result<AdminReportDto>>
{
    public Task<Result<AdminReportDto>> Handle(GetAdminReportQuery request, CancellationToken cancellationToken) =>
        service.GetAsync(request.ActorId, request.ReportId, cancellationToken);
}
