using HawalekNow.Domain.Modules.Reports;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HawalekNow.Infrastructure.Modules.Reports;

public sealed class ReportConfiguration : IEntityTypeConfiguration<Report>
{
    public void Configure(EntityTypeBuilder<Report> builder)
    {
        builder.ToTable("Reports", "reports", table =>
        {
            table.HasCheckConstraint("CK_Reports_Kind", "[Kind] IN (1,2)");
            table.HasCheckConstraint("CK_Reports_Status", "[Status] IN (1,2,3,4)");
            table.HasCheckConstraint("CK_Reports_Review", "([Status]=1 AND [ReviewedBy] IS NULL AND [ReviewReason] IS NULL AND [ReviewedAt] IS NULL) OR ([Status] IN (2,3,4) AND [ReviewedBy] IS NOT NULL AND [ReviewedAt] IS NOT NULL AND [ReviewReason] IS NOT NULL AND LEN(LTRIM(RTRIM([ReviewReason]))) BETWEEN 1 AND 1000)");
        });
        builder.HasKey(value => value.Id);
        builder.Ignore(value => value.ValidatedEvent);
        builder.Property(value => value.Reason).HasMaxLength(40).IsRequired();
        builder.Property(value => value.Note).HasMaxLength(2000);
        builder.Property(value => value.ImageKey).HasMaxLength(32).IsUnicode(false);
        builder.Property(value => value.RowVersion).IsRowVersion();
        builder.Property(value => value.ReviewReason).HasMaxLength(1000);
        builder.HasIndex(value => new { value.CreatedAt, value.Id });
        builder.HasIndex(value => new { value.ReporterId, value.CreatedAt });
        builder.HasIndex(value => value.ImageKey).IsUnique().HasFilter("[ImageKey] IS NOT NULL");
        // No cascading content/account foreign keys: reports retain private evidence after target deletion.
    }
}
