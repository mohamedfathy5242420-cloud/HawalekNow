using MediatR;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Application.Modules.Reports.Models;
using HawalekNow.Application.Modules.Reports.Validation;
using HawalekNow.Domain.Modules.Reports;

namespace HawalekNow.Application.Modules.Reports.Features.Review.GetAdminReport;

public sealed record GetAdminReportQuery(Guid ActorId, Guid ReportId) : IRequest<Result<AdminReportDto>>;
