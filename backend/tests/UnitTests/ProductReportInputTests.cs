using HawalekNow.Application.Modules.Reports.Features.Creation.CreateProductReport;
using HawalekNow.Domain.Modules.Reports;

namespace HawalekNow.UnitTests;

public sealed class ProductReportInputTests
{
    [Theory]
    [InlineData("WrongPrice", true)]
    [InlineData("WrongAvailability", true)]
    [InlineData("MisleadingContent", true)]
    [InlineData("ProhibitedProduct", true)]
    [InlineData("Other", true)]
    [InlineData("WrongLocation", false)]
    [InlineData("", false)]
    [InlineData(" ", false)]
    [InlineData("unknown", false)]
    public void Product_reason_is_required_and_target_specific(string reason, bool valid) =>
        Assert.Equal(valid, new CreateProductReportValidator().Validate(new CreateProductReportCommand(Guid.NewGuid(), Guid.NewGuid(), reason)).IsValid);

    [Fact]
    public void Owner_target_note_and_readable_optional_image_are_validated()
    {
        var valid = new CreateProductReportCommand(Guid.NewGuid(), Guid.NewGuid(), "Other");
        var validator = new CreateProductReportValidator();
        Assert.True(validator.Validate(valid with { Note = new string('م', 2000) }).IsValid);
        Assert.False(validator.Validate(valid with { Note = new string('م', 2001) }).IsValid);
        Assert.False(validator.Validate(valid with { Note = "private\0note" }).IsValid);
        Assert.False(validator.Validate(valid with { ActorId = Guid.Empty }).IsValid);
        Assert.False(validator.Validate(valid with { TargetId = Guid.Empty }).IsValid);
        var closed = new MemoryStream();
        closed.Dispose();
        Assert.False(validator.Validate(valid with { Image = closed }).IsValid);
    }

    [Fact]
    public void Creation_keeps_private_identities_and_starts_open_without_a_content_action()
    {
        var reporter = Guid.NewGuid();
        var merchant = Guid.NewGuid();
        var report = Report.Create(reporter, Guid.NewGuid(), Guid.NewGuid(), merchant, " Other ", " note ", null, DateTimeOffset.UtcNow);
        Assert.Equal(reporter, report.ReporterId);
        Assert.Equal(merchant, report.MerchantUserId);
        Assert.Equal("Other", report.Reason);
        Assert.Equal("note", report.Note);
        Assert.Equal(ReportStatus.Open, report.Status);
        Assert.Equal(ReportTargetKind.Product, report.Kind);
        Assert.Throws<ArgumentException>(() => Report.Create(reporter, Guid.Empty, Guid.NewGuid(), merchant, "Other", null, null, DateTimeOffset.UtcNow));
        Assert.Throws<ArgumentException>(() => Report.Create(reporter, Guid.NewGuid(), Guid.NewGuid(), merchant, "WrongLocation", null, null, DateTimeOffset.UtcNow));
        Assert.Throws<ArgumentException>(() => Report.Create(reporter, Guid.NewGuid(), Guid.NewGuid(), merchant, "Other", null, "../private", DateTimeOffset.UtcNow));
    }
}
