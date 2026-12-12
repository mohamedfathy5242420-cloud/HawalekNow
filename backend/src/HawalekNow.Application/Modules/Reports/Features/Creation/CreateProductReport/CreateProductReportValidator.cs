using FluentValidation;
using HawalekNow.Application.Modules.Reports.Models;
using HawalekNow.Domain.Modules.Reports;

namespace HawalekNow.Application.Modules.Reports.Features.Creation.CreateProductReport;

public sealed class CreateProductReportValidator : AbstractValidator<CreateProductReportCommand>
{
    public CreateProductReportValidator()
    {
        RuleFor(value => value.ActorId).NotEmpty();
        RuleFor(value => value.TargetId).NotEmpty();
        RuleFor(value => value.Reason).Must(ReportReasonRules.Product);
        RuleFor(value => value.Note).Must(ReportReasonRules.Note);
        RuleFor(value => value.Image).Must(value => value is null || value.CanRead);
    }
}
