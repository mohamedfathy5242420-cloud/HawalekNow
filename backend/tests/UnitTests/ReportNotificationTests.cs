using HawalekNow.Domain.Modules.Notifications;

namespace HawalekNow.UnitTests;

public sealed class ReportNotificationTests
{
    [Fact]
    public void Notification_identity_is_per_report_and_acceptance_is_terminal()
    {
        var id = Guid.NewGuid();
        var message = Guid.NewGuid();
        var notification = ReportNotification.Create(id, Guid.NewGuid(), Guid.NewGuid(), "Product", message, DateTimeOffset.UtcNow);
        Assert.Equal(id, notification.ReportId);
        Assert.Equal(message, notification.MessageId);
        Assert.Null(notification.SmtpAcceptedAt);
        Assert.True(notification.TryAccept(DateTimeOffset.UtcNow));
        Assert.False(notification.TryAccept(DateTimeOffset.UtcNow));
        Assert.False(notification.TrySuppress(DateTimeOffset.UtcNow));
    }

    [Fact]
    public void Suppression_and_acceptance_cannot_both_happen()
    {
        var notification = ReportNotification.Create(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "PickupPoint", Guid.NewGuid(), DateTimeOffset.UtcNow);
        Assert.False(notification.TrySuppress(default));
        Assert.True(notification.TrySuppress(DateTimeOffset.UtcNow));
        Assert.False(notification.TrySuppress(DateTimeOffset.UtcNow));
        Assert.False(notification.TryAccept(DateTimeOffset.UtcNow));
    }

    [Fact]
    public void Empty_or_unknown_target_identifiers_cannot_form_a_notification()
    {
        Assert.Throws<ArgumentException>(() => ReportNotification.Create(Guid.Empty, Guid.NewGuid(), Guid.NewGuid(), "Product", Guid.NewGuid(), DateTimeOffset.UtcNow));
        Assert.Throws<ArgumentException>(() => ReportNotification.Create(Guid.NewGuid(), Guid.Empty, Guid.NewGuid(), "Product", Guid.NewGuid(), DateTimeOffset.UtcNow));
        Assert.Throws<ArgumentException>(() => ReportNotification.Create(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "private-arbitrary-text", Guid.NewGuid(), DateTimeOffset.UtcNow));
    }
}
