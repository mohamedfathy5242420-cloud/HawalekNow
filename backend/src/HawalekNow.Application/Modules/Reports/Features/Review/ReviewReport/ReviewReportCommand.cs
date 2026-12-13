using MediatR;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Application.Modules.Reports.Models;
using HawalekNow.Application.Modules.Reports.Validation;
using HawalekNow.Domain.Modules.Reports;

namespace HawalekNow.Application.Modules.Reports.Features.Review.ReviewReport;

public sealed record ReviewReportCommand(Guid ActorId, Guid ReportId, string Status, string RowVersion, string Reason) : IRequest<Result<AdminReportDto>>;
