using HawalekNow.Domain.Modules.Notifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HawalekNow.Infrastructure.Modules.Notifications;

public sealed class ReportNotificationConfiguration : IEntityTypeConfiguration<ReportNotification>
{
    public void Configure(EntityTypeBuilder<ReportNotification> builder)
    {
        builder.ToTable("ReportNotifications", "notifications", table =>
        {
            table.HasCheckConstraint("CK_ReportNotifications_TargetKind", "[TargetKind] IN ('Product','PickupPoint')");
            table.HasCheckConstraint("CK_ReportNotifications_Outcome", "[SmtpAcceptedAt] IS NULL OR [SuppressedAt] IS NULL");
        });
        // One intention per valid report, regardless of how many deliveries are attempted.
        builder.HasKey(value => value.ReportId);
        builder.Property(value => value.TargetKind).HasMaxLength(20).IsUnicode(false);
        builder.HasIndex(value => value.MessageId).IsUnique();
    }
}
