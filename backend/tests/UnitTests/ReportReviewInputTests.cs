using HawalekNow.Application.Modules.Reports.Features.Review.GetAdminReports;
using HawalekNow.Application.Modules.Reports.Features.Review.ReviewReport;

namespace HawalekNow.UnitTests;

public sealed class ReportReviewInputTests
{
    [Theory]
    [InlineData(1, 1, true)]
    [InlineData(100000, 50, true)]
    [InlineData(0, 20, false)]
    [InlineData(100001, 20, false)]
    [InlineData(1, 0, false)]
    [InlineData(1, 51, false)]
    public void Review_queue_pages_are_bounded(int page, int size, bool valid) =>
        Assert.Equal(valid, new GetAdminReportsValidator().Validate(new GetAdminReportsQuery(Guid.NewGuid(), page, size)).IsValid);

    [Theory]
    [InlineData("UnderReview", true)]
    [InlineData("Resolved", true)]
    [InlineData("Dismissed", true)]
    [InlineData("Open", false)]
    [InlineData("99", false)]
    [InlineData("unknown", false)]
    [InlineData("", false)]
    public void Requested_state_is_a_known_manual_transition(string state, bool valid) =>
        Assert.Equal(valid, new ReviewReportValidator().Validate(new ReviewReportCommand(Guid.NewGuid(), Guid.NewGuid(),
            state, Convert.ToBase64String(new byte[8]), "manual reason")).IsValid);

    [Fact]
    public void Reason_and_eight_byte_version_are_required()
    {
        var request = new ReviewReportCommand(Guid.NewGuid(), Guid.NewGuid(), "UnderReview", Convert.ToBase64String(new byte[8]), "reason");
        var validator = new ReviewReportValidator();
        Assert.False(validator.Validate(request with { RowVersion = "invalid" }).IsValid);
        Assert.False(validator.Validate(request with { RowVersion = Convert.ToBase64String(new byte[7]) }).IsValid);
        Assert.False(validator.Validate(request with { Reason = " " }).IsValid);
        Assert.False(validator.Validate(request with { Reason = new string('x', 1001) }).IsValid);
        Assert.False(validator.Validate(request with { ActorId = Guid.Empty }).IsValid);
        Assert.False(validator.Validate(request with { ReportId = Guid.Empty }).IsValid);
    }
}
