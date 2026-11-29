using HawalekNow.Domain.Modules.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HawalekNow.Infrastructure.Modules.Catalog;

public sealed class ProductListingConfiguration : IEntityTypeConfiguration<ProductListing>
{
    public void Configure(EntityTypeBuilder<ProductListing> builder)
    {
        builder.ToTable("ProductListings", "catalog", table =>
        {
            table.HasCheckConstraint("CK_ProductListings_Price", "[Price] >= 0");
            table.HasCheckConstraint("CK_ProductListings_Availability", "[Availability] IN (1,2,3)");
        });
        builder.HasKey(value => value.Id); builder.Property(value => value.RowVersion).IsRowVersion();
        builder.Property(value => value.Price).HasPrecision(18, 2).IsRequired();
        builder.HasIndex(value => new { value.ProductId, value.BranchId }).IsUnique();
        builder.HasIndex(value => new { value.BranchId, value.StoreId });
        builder.HasOne<Product>().WithMany().HasForeignKey(value => new { value.ProductId, value.StoreId })
            .HasPrincipalKey(value => new { value.Id, value.StoreId }).OnDelete(DeleteBehavior.Cascade);
        // Branch(Id,StoreId) is a primitive cross-schema FK added by the global migration.
    }
}
