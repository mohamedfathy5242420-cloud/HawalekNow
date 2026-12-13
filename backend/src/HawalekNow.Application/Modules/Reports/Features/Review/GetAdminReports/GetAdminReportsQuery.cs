using MediatR;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Application.Modules.Reports.Models;
using HawalekNow.Application.Modules.Reports.Validation;
using HawalekNow.Domain.Modules.Reports;

namespace HawalekNow.Application.Modules.Reports.Features.Review.GetAdminReports;

public sealed record GetAdminReportsQuery(Guid ActorId, int Page = 1, int PageSize = 20) : IRequest<Result<ReportPage>>;
