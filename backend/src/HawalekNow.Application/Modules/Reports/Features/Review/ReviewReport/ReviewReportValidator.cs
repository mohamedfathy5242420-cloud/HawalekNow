using FluentValidation;
using HawalekNow.Application.Modules.Reports.Models;
using HawalekNow.Application.Modules.Reports.Validation;
using HawalekNow.Domain.Modules.Reports;

namespace HawalekNow.Application.Modules.Reports.Features.Review.ReviewReport;

public sealed class ReviewReportValidator : AbstractValidator<ReviewReportCommand>
{
    public ReviewReportValidator()
    {
        RuleFor(value => value.ActorId).NotEmpty();
        RuleFor(value => value.ReportId).NotEmpty();
        RuleFor(value => value.Status).Must(ReportReviewInput.State);
        RuleFor(value => value.RowVersion).Must(ReportReviewInput.Version);
        RuleFor(value => value.Reason).Must(ReportReasonRules.Review);
    }
}
