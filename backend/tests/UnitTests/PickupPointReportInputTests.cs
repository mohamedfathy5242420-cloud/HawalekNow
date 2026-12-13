using HawalekNow.Application.Modules.Reports.Features.Creation.CreatePickupPointReport;
using HawalekNow.Domain.Modules.Reports;

namespace HawalekNow.UnitTests;

public sealed class PickupPointReportInputTests
{
    [Theory]
    [InlineData("WrongLocation", true)]
    [InlineData("MissingLocation", true)]
    [InlineData("UnsafeLocation", true)]
    [InlineData("UnusedLocation", true)]
    [InlineData("RequestAlternativeLocation", true)]
    [InlineData("Other", true)]
    [InlineData("WrongPrice", false)]
    [InlineData("", false)]
    [InlineData("unknown", false)]
    public void Pickup_reasons_are_distinct_from_product_reasons(string reason, bool valid) =>
        Assert.Equal(valid, new CreatePickupPointReportValidator().Validate(
            new CreatePickupPointReportCommand(Guid.NewGuid(), Guid.NewGuid(), reason)).IsValid);

    [Fact]
    public void Pickup_identity_note_and_image_use_the_same_private_limits()
    {
        var request = new CreatePickupPointReportCommand(Guid.NewGuid(), Guid.NewGuid(), "Other");
        var validator = new CreatePickupPointReportValidator();
        Assert.False(validator.Validate(request with { ActorId = Guid.Empty }).IsValid);
        Assert.False(validator.Validate(request with { TargetId = Guid.Empty }).IsValid);
        Assert.False(validator.Validate(request with { Note = new string('x', 2001) }).IsValid);
        Assert.True(validator.Validate(request with { Note = new string('x', 2000) }).IsValid);
        var report = Report.Create(request.ActorId, request.TargetId, Guid.NewGuid(), Guid.NewGuid(),
            request.Reason, null, null, DateTimeOffset.UtcNow, ReportTargetKind.PickupPoint);
        Assert.Equal(ReportTargetKind.PickupPoint, report.Kind);
    }
}
