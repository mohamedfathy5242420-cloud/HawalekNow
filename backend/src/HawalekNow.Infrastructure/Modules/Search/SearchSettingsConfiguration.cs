using HawalekNow.Domain.Modules.Search;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HawalekNow.Infrastructure.Modules.Search;

public sealed class SearchSettingsConfiguration : IEntityTypeConfiguration<SearchSettings>
{
    public void Configure(EntityTypeBuilder<SearchSettings> builder)
    {
        builder.ToTable("Settings", "search", table => table.HasCheckConstraint("CK_SearchSettings_Singleton", $"[Id]='{SearchSettings.SingletonId:D}'"));
        builder.HasKey(value => value.Id);
        builder.Property(value => value.Id).ValueGeneratedNever();
        builder.Property(value => value.ShowUnavailable).HasDefaultValue(true);
        builder.Property(value => value.RowVersion).IsRowVersion();
        builder.HasData(new { Id = SearchSettings.SingletonId, ShowUnavailable = true });
    }
}
