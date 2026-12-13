using MediatR;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Application.Modules.Reports.Abstractions;
using HawalekNow.Application.Modules.Reports.Models;
using HawalekNow.Application.Modules.Reports.Validation;
using HawalekNow.Domain.Modules.Reports;

namespace HawalekNow.Application.Modules.Reports.Features.Review.ReviewReport;

public sealed class ReviewReportHandler(IReportReviewService service) : IRequestHandler<ReviewReportCommand, Result<AdminReportDto>>
{
    public Task<Result<AdminReportDto>> Handle(ReviewReportCommand request, CancellationToken cancellationToken) =>
        service.ReviewAsync(request.ActorId, request.ReportId, request.Status, request.RowVersion, request.Reason, cancellationToken);
}
