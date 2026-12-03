using HawalekNow.Domain.Modules.Catalog;

namespace HawalekNow.UnitTests;

public sealed class ProductPublicationTests
{
    [Theory]
    [InlineData(0, true, true, 1, true, true, false)]
    [InlineData(1, false, true, 1, true, true, false)]
    [InlineData(1, true, false, 1, true, true, false)]
    [InlineData(1, true, true, 0, true, true, false)]
    [InlineData(1, true, true, 1, false, true, false)]
    [InlineData(1, true, true, 1, true, false, false)]
    [InlineData(1, true, true, 1, true, true, true)]
    [InlineData(5, true, true, 2, true, true, true)]
    public void Publishing_requires_complete_content_and_current_store_eligibility(int images, bool category, bool categoryValid, int listings, bool listingsValid, bool storeEligible, bool expected)
    {
        Assert.True(ProductText.TryCreate("منتج", "س", null, out var text));
        var now = DateTimeOffset.UtcNow;
        var product = Product.Create(Guid.NewGuid(), text!, category ? Guid.NewGuid() : null, now);
        for (var index = 0; index < images; index++)
            product.AddImage(Variant(), Variant(), now);
        Assert.Equal(expected, product.TryPublish(storeEligible, new(categoryValid, listings, listingsValid), now.AddMinutes(1)));
        Assert.Equal(expected ? ProductStatus.Published : ProductStatus.Draft, product.Status);
        if (!expected)
            Assert.Equal(now, product.LastUpdatedAt);
    }

    [Fact]
    public void Published_product_cannot_lose_last_image_or_category_and_activity_drafting_preserves_its_content()
    {
        var now = DateTimeOffset.UtcNow;
        Assert.True(ProductText.TryCreate("Name", "Details", null, out var text));
        var category = Guid.NewGuid();
        var product = Product.Create(Guid.NewGuid(), text!, category, now);
        var image = product.AddImage(Variant(), Variant(), now);
        Assert.True(product.TryPublish(true, new(true, 1, true), now));
        Assert.False(product.RemoveImage(image.Id, now));
        Assert.Single(product.Images);
        Assert.Throws<InvalidOperationException>(() => product.Update(text!, null, now));
        Assert.Equal(category, product.CategoryId);
        product.MoveToDraft(now.AddDays(1));
        Assert.Equal(ProductStatus.Draft, product.Status);
        Assert.Equal(category, product.CategoryId);
        Assert.Single(product.Images);
        Assert.True(product.RemoveImage(image.Id, now.AddDays(1)));
        Assert.Empty(product.Images);
    }

    private static ImageVariant Variant() => new(Guid.NewGuid().ToString("N"), 2, 2, 8);
}
