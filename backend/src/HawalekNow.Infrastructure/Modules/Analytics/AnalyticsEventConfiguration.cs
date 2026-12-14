using HawalekNow.Domain.Modules.Analytics;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HawalekNow.Infrastructure.Modules.Analytics;

public sealed class AnalyticsEventConfiguration : IEntityTypeConfiguration<AnalyticsEvent>
{
    public void Configure(EntityTypeBuilder<AnalyticsEvent> builder)
    {
        builder.ToTable("Events", "analytics", table =>
        {
            table.HasCheckConstraint("CK_Analytics_Kind", "[Kind] BETWEEN 1 AND 7");
            table.HasCheckConstraint("CK_Analytics_Target", "([TargetKind]=1 AND [Kind] IN (1,2,4,5,6)) OR ([TargetKind]=2 AND [Kind] IN (3,4,5,7))");
        });
        builder.HasKey(value => value.Id);
        builder.Property(value => value.ActorKey).HasMaxLength(64).IsUnicode(false).UseCollation("Latin1_General_100_BIN2").IsRequired();
        builder.HasIndex(value => new { value.ActorKey, value.RequestId }).IsUnique();
        builder.HasIndex(value => new { value.ActorKey, value.TargetKind, value.TargetId, value.Kind, value.OccurredAt }).HasFilter("[Counted] = 1");
        builder.HasIndex(value => new { value.StoreId, value.TargetKind, value.TargetId, value.Kind, value.Counted });
        // No account/visitor relationship or cross-module cascading foreign keys.
    }
}
