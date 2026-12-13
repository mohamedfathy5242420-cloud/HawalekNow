using MediatR;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Application.Modules.Reports.Abstractions;
using HawalekNow.Application.Modules.Reports.Models;
using HawalekNow.Application.Modules.Reports.Validation;
using HawalekNow.Domain.Modules.Reports;

namespace HawalekNow.Application.Modules.Reports.Features.Review.GetReportAttachment;

public sealed class GetReportAttachmentHandler(IReportReviewService service) : IRequestHandler<GetReportAttachmentQuery, Result<byte[]>>
{
    public Task<Result<byte[]>> Handle(GetReportAttachmentQuery request, CancellationToken cancellationToken) =>
        service.AttachmentAsync(request.ActorId, request.ReportId, cancellationToken);
}
