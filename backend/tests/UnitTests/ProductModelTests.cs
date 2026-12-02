using HawalekNow.Domain.Modules.Catalog;

namespace HawalekNow.UnitTests;

public sealed class ProductModelTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 29, 9, 0, 0, TimeSpan.FromHours(2));
    private static ProductText Text(string name = "منتج", string details = "المقاس واللون", string? notes = null)
    {
        Assert.True(ProductText.TryCreate(name, details, notes, out var text));
        return text!;
    }

    private static ImageVariant Variant() => new(Guid.NewGuid().ToString("N"), 100, 80, 200);
    [Theory]
    [InlineData(null, "details", null)]
    [InlineData(" ", "details", null)]
    [InlineData("name", null, null)]
    [InlineData("name", "\t\r\n", null)]
    [InlineData("bad\0name", "details", null)]
    [InlineData("name", "bad\0details", null)]
    [InlineData("name", "details", "bad\u0001notes")]
    public void Required_text_and_control_characters_are_validated(string? name, string? details, string? notes) => Assert.False(ProductText.TryCreate(name, details, notes, out _));
    [Fact]
    public void Text_uses_single_unicode_fields_and_accepts_short_details_and_multiline_free_text()
    {
        var text = Text(" اسم Mixed ", " س ", " \r\n خامة\tCotton ");
        var product = Product.Create(Guid.NewGuid(), text, null, Now);
        Assert.Equal("اسم Mixed", product.Name);
        Assert.Equal("س", product.Details);
        Assert.Equal("خامة\tCotton", product.Notes);
        Assert.Equal(ProductStatus.Draft, product.Status);
        Assert.Null(product.CategoryId);
        Assert.Equal(Now.ToUniversalTime(), product.CreatedAt);
        Assert.Equal(TimeSpan.Zero, product.LastUpdatedAt.Offset);
        Assert.Null(Text(notes: " \t ").Notes);
        Assert.True(ProductText.TryCreate("Name", "Size M\nColour blue", null, out _));
    }

    [Theory]
    [InlineData(200, 4000, 2000, true)]
    [InlineData(201, 4000, 2000, false)]
    [InlineData(200, 4001, 2000, false)]
    [InlineData(200, 4000, 2001, false)]
    public void Text_matches_unicode_storage_limits(int name, int details, int notes, bool valid) => Assert.Equal(valid, ProductText.TryCreate(new string('ع', name), new string('د', details), new string('ن', notes), out _));
    [Fact]
    public void Invalid_reference_does_not_partially_update_text_or_timestamp()
    {
        Assert.Throws<ArgumentException>(() => Product.Create(Guid.Empty, Text(), null, Now));
        var product = Product.Create(Guid.NewGuid(), Text(), null, Now);
        Assert.Throws<ArgumentException>(() => product.Update(Text("Changed"), Guid.Empty, Now.AddDays(1)));
        Assert.Equal("منتج", product.Name);
        Assert.Equal(Now, product.LastUpdatedAt);
        var category = Guid.NewGuid();
        product.Update(Text("Updated"), category, Now.AddHours(1));
        Assert.Equal(category, product.CategoryId);
        Assert.Equal(Now.AddHours(1), product.LastUpdatedAt);
    }

    [Fact]
    public void Images_enforce_five_unique_slots_and_one_primary_and_promote_after_removal()
    {
        var product = Product.Create(Guid.NewGuid(), Text(), null, Now);
        for (var index = 0; index < 5; index++)
            product.AddImage(Variant(), Variant(), Now);
        Assert.Equal(5, product.Images.Count);
        Assert.Single(product.Images, image => image.IsPrimary);
        Assert.Throws<InvalidOperationException>(() => product.AddImage(Variant(), Variant(), Now));
        var selected = product.Images.Last();
        Assert.True(product.SelectPrimaryImage(selected.Id, Now.AddHours(1)));
        Assert.Equal(selected.Id, Assert.Single(product.Images, image => image.IsPrimary).Id);
        Assert.False(product.SelectPrimaryImage(Guid.NewGuid(), Now));
        Assert.False(product.RemoveImage(Guid.NewGuid(), Now));
        Assert.True(product.RemoveImage(selected.Id, Now.AddHours(2)));
        Assert.Equal(1, Assert.Single(product.Images, image => image.IsPrimary).Position);
        product.AddImage(Variant(), Variant(), Now);
        Assert.Equal(5, product.Images.Select(image => image.Position).Distinct().Count());
        foreach (var image in product.Images.ToArray())
            Assert.True(product.RemoveImage(image.Id, Now));
        Assert.Empty(product.Images);
        Assert.Equal(ProductStatus.Draft, product.Status);
    }

    [Fact]
    public void Variant_keys_are_internal_and_cannot_be_reused_in_the_same_product()
    {
        Assert.Throws<ArgumentException>(() => new ImageVariant("../../file.png", 1, 1, 1));
        Assert.Throws<ArgumentException>(() => new ImageVariant(new string('A', 32), 1, 1, 1));
        Assert.Throws<ArgumentException>(() => new ImageVariant(new string('a', 32), 0, 1, 1));
        Assert.Throws<ArgumentException>(() => new ImageVariant(new string('a', 32), 1, 1, 0));
        var product = Product.Create(Guid.NewGuid(), Text(), null, Now);
        var variant = Variant();
        Assert.Throws<ArgumentException>(() => product.AddImage(variant, variant, Now));
        product.AddImage(variant, Variant(), Now);
        Assert.Throws<ArgumentException>(() => product.AddImage(Variant(), variant, Now));
        Assert.Single(product.Images);
    }
}
