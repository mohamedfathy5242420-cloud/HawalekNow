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
        });
        builder.HasKey(value => value.Id);
        builder.Property(value => value.Reason).HasMaxLength(40).IsRequired();
        builder.Property(value => value.Note).HasMaxLength(2000);
        builder.Property(value => value.ImageKey).HasMaxLength(32).IsUnicode(false);
        builder.Property(value => value.RowVersion).IsRowVersion();
        builder.HasIndex(value => new { value.CreatedAt, value.Id });
        builder.HasIndex(value => new { value.ReporterId, value.CreatedAt });
        builder.HasIndex(value => value.ImageKey).IsUnique().HasFilter("[ImageKey] IS NOT NULL");
        // No cascading content/account foreign keys: reports retain private evidence after target deletion.
    }
}
