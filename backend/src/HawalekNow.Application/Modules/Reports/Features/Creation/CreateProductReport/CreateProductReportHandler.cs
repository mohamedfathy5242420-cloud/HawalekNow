using MediatR;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Application.Modules.Reports.Abstractions;
using HawalekNow.Application.Modules.Reports.Models;
using HawalekNow.Domain.Modules.Reports;

namespace HawalekNow.Application.Modules.Reports.Features.Creation.CreateProductReport;

public sealed class CreateProductReportHandler(IReportService service) : IRequestHandler<CreateProductReportCommand, Result<ReportReceipt>>
{
    public Task<Result<ReportReceipt>> Handle(CreateProductReportCommand request, CancellationToken cancellationToken) =>
        service.CreateProductAsync(request.ActorId, request.TargetId, request.Reason, request.Note, request.Image, cancellationToken);
}
