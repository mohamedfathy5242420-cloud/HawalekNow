using MediatR;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Application.Modules.Reports.Models;
using HawalekNow.Domain.Modules.Reports;

namespace HawalekNow.Application.Modules.Reports.Features.Creation.CreateProductReport;

public sealed record CreateProductReportCommand(Guid ActorId, Guid TargetId, string Reason, string? Note = null, Stream? Image = null) : IRequest<Result<ReportReceipt>>;
