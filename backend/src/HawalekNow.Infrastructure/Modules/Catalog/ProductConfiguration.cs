using HawalekNow.Domain.Modules.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HawalekNow.Infrastructure.Modules.Catalog;

public sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products", "catalog", table =>
        {
            table.HasCheckConstraint("CK_Products_Text", "LEN(LTRIM(RTRIM([Name]))) > 0 AND LEN(LTRIM(RTRIM([Details]))) > 0");
            table.HasCheckConstraint("CK_Products_Visibility", "([IsHidden] = 0 AND [HiddenReason] IS NULL) OR ([IsHidden] = 1 AND [HiddenReason] IS NOT NULL AND LEN(LTRIM(RTRIM([HiddenReason]))) > 0)");
            table.HasCheckConstraint("CK_Products_Status", "[Status] IN (1,2) AND ([Status] <> 2 OR [CategoryId] IS NOT NULL)");
            table.HasCheckConstraint("CK_Products_Trash", "([DeletedAt] IS NULL AND [PurgeAt] IS NULL AND [DeletionGeneration] IS NULL AND [DeletedBy] IS NULL AND [ScheduledPurgeJobId] IS NULL) OR ([DeletedAt] IS NOT NULL AND [PurgeAt] IS NOT NULL AND [PurgeAt] = DATEADD(day,30,[DeletedAt]) AND [DeletionGeneration] IS NOT NULL AND [DeletionGeneration] <> '00000000-0000-0000-0000-000000000000' AND [DeletedBy] IS NOT NULL AND [DeletedBy] <> '00000000-0000-0000-0000-000000000000' AND ([ScheduledPurgeJobId] IS NULL OR LEN(LTRIM(RTRIM([ScheduledPurgeJobId]))) > 0))");
        });
        builder.HasKey(value => value.Id);
        builder.HasAlternateKey(value => new { value.Id, value.StoreId });
        builder.Property(value => value.Name).HasMaxLength(200).IsRequired();
        builder.Property(value => value.Details).HasMaxLength(4000).IsRequired();
        builder.Property(value => value.Notes).HasMaxLength(2000);
        builder.Property(value => value.HiddenReason).HasMaxLength(1000);
        builder.Property(value => value.RowVersion).IsRowVersion();
        builder.Property(value => value.ScheduledPurgeJobId).HasMaxLength(100);
        builder.HasIndex(value => value.PurgeAt).HasFilter("[DeletedAt] IS NOT NULL");
        builder.HasIndex(value => value.StoreId);
        builder.HasOne<Category>().WithMany().HasForeignKey(value => value.CategoryId).OnDelete(DeleteBehavior.ClientNoAction);
        builder.HasMany(value => value.Images).WithOne().HasForeignKey(value => value.ProductId).OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(value => value.Images).HasField("images").UsePropertyAccessMode(PropertyAccessMode.Field);
        // The Store FK is primitive DDL in the global migration, preserving module entity boundaries.
    }
}

public sealed class ProductImageConfiguration : IEntityTypeConfiguration<ProductImage>
{
    public void Configure(EntityTypeBuilder<ProductImage> builder)
    {
        builder.ToTable("ProductImages", "catalog", table =>
        {
            table.HasCheckConstraint("CK_ProductImages_Position", "[Position] BETWEEN 1 AND 5");
            table.HasCheckConstraint("CK_ProductImages_Measurements", "[DisplayWidth] > 0 AND [DisplayHeight] > 0 AND [DisplayLength] > 0 AND [ThumbnailWidth] > 0 AND [ThumbnailHeight] > 0 AND [ThumbnailLength] > 0");
            table.HasCheckConstraint("CK_ProductImages_Keys", "LEN([DisplayKey]) = 32 AND [DisplayKey] NOT LIKE '%[^0-9a-f]%' COLLATE Latin1_General_100_BIN2 AND LEN([ThumbnailKey]) = 32 AND [ThumbnailKey] NOT LIKE '%[^0-9a-f]%' COLLATE Latin1_General_100_BIN2 AND [DisplayKey] <> [ThumbnailKey]");
        });
        builder.HasKey(value => value.Id);
        builder.Property(value => value.DisplayKey).HasMaxLength(32).IsUnicode(false);
        builder.Property(value => value.ThumbnailKey).HasMaxLength(32).IsUnicode(false);
        builder.HasIndex(value => value.DisplayKey).IsUnique();
        builder.HasIndex(value => value.ThumbnailKey).IsUnique();
        builder.HasIndex(value => new { value.ProductId, value.Position }).IsUnique();
        builder.HasIndex(value => value.ProductId).IsUnique().HasFilter("[IsPrimary] = 1");
    }
}
