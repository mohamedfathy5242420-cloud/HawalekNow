using HawalekNow.Domain.Modules.Favorites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HawalekNow.Infrastructure.Modules.Favorites;

public sealed class StoreFavoriteConfiguration : IEntityTypeConfiguration<StoreFavorite>
{
    public void Configure(EntityTypeBuilder<StoreFavorite> builder)
    {
        builder.ToTable("Stores", "favorites");
        builder.HasKey(value => new { value.OwnerId, value.TargetId });
        builder.HasIndex(value => new { value.OwnerId, value.SavedAt, value.TargetId });
    }
}
