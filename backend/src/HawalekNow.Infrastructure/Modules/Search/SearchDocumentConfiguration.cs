using HawalekNow.Domain.Modules.Search;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HawalekNow.Infrastructure.Modules.Search;

public sealed class SearchDocumentConfiguration : IEntityTypeConfiguration<SearchDocument>
{
    public void Configure(EntityTypeBuilder<SearchDocument> builder)
    {
        builder.ToTable("Documents", "search");
        builder.HasKey(value => value.Id);
        builder.HasIndex(value => new { value.Kind, value.SourceId }).IsUnique();
        builder.Property(value => value.Kind).HasMaxLength(20);
        builder.Property(value => value.NameText).IsRequired();
        builder.Property(value => value.SearchText).IsRequired();
    }
}
