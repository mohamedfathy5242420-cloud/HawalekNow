using HawalekNow.Domain.Modules.Favorites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HawalekNow.Infrastructure.Modules.Favorites;

public sealed class ProductFavoriteConfiguration : IEntityTypeConfiguration<ProductFavorite>
{
    public void Configure(EntityTypeBuilder<ProductFavorite> builder)
    {
        builder.ToTable("Products", "favorites");
        builder.HasKey(value => new { value.OwnerId, value.TargetId });
        builder.HasIndex(value => new { value.OwnerId, value.SavedAt, value.TargetId });
    }
}
