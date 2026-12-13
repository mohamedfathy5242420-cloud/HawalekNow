using MediatR;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Application.Modules.Reports.Abstractions;
using HawalekNow.Application.Modules.Reports.Models;
using HawalekNow.Domain.Modules.Reports;

namespace HawalekNow.Application.Modules.Reports.Features.Creation.CreatePickupPointReport;

public sealed class CreatePickupPointReportHandler(IReportService service) : IRequestHandler<CreatePickupPointReportCommand, Result<ReportReceipt>>
{
    public Task<Result<ReportReceipt>> Handle(CreatePickupPointReportCommand request, CancellationToken cancellationToken) =>
        service.CreatePickupPointAsync(request.ActorId, request.TargetId, request.Reason, request.Note, request.Image, cancellationToken);
}
