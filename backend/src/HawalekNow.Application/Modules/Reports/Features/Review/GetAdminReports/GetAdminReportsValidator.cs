using FluentValidation;
using HawalekNow.Application.Modules.Reports.Models;
using HawalekNow.Application.Modules.Reports.Validation;
using HawalekNow.Domain.Modules.Reports;

namespace HawalekNow.Application.Modules.Reports.Features.Review.GetAdminReports;

public sealed class GetAdminReportsValidator : AbstractValidator<GetAdminReportsQuery>
{
    public GetAdminReportsValidator()
    {
        RuleFor(value => value.ActorId).NotEmpty();
        RuleFor(value => value.Page).InclusiveBetween(1, 100000);
        RuleFor(value => value.PageSize).InclusiveBetween(1, 50);
    }
}
