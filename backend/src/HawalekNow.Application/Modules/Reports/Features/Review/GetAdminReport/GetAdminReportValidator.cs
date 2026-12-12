using FluentValidation;
using HawalekNow.Application.Modules.Reports.Models;
using HawalekNow.Application.Modules.Reports.Validation;
using HawalekNow.Domain.Modules.Reports;

namespace HawalekNow.Application.Modules.Reports.Features.Review.GetAdminReport;

public sealed class GetAdminReportValidator : AbstractValidator<GetAdminReportQuery>
{
    public GetAdminReportValidator()
    {
        RuleFor(value => value.ActorId).NotEmpty();
        RuleFor(value => value.ReportId).NotEmpty();
    }
}
