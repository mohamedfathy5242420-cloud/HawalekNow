using HawalekNow.Domain.Modules.Catalog;

namespace HawalekNow.UnitTests;

public sealed class ProductModerationTests
{
    [Fact]
    public void Administrative_hide_survives_text_edit_Draft_transition_publication_and_Trash_restore_until_explicitly_cleared()
    {
        var now = DateTimeOffset.UtcNow;
        Assert.True(ProductText.TryCreate("name", "details", null, out var text));
        var product = Product.Create(Guid.NewGuid(), text!, Guid.NewGuid(), now);
        product.AddImage(new(Guid.NewGuid().ToString("N"), 2, 2, 8), new(Guid.NewGuid().ToString("N"), 1, 1, 8), now);
        Assert.True(product.TryPublish(true, new(true, 1, true), now));
        Assert.True(product.SetHidden(true, "  review hold  ", now));
        product.Update(text!, product.CategoryId, now);
        product.MoveToDraft(now);
        Assert.True(product.TryPublish(true, new(true, 1, true), now));
        Assert.True(product.IsHidden);
        Assert.Equal("review hold", product.HiddenReason);
        Assert.True(product.RequestDelete(Guid.NewGuid(), now));
        Assert.False(product.SetHidden(false, "cannot edit Trash", now));
        Assert.True(product.Restore(new(true, 1, true), now.AddDays(1)));
        Assert.True(product.IsHidden);
        Assert.True(product.SetHidden(false, "publication reviewed", now.AddDays(1)));
        Assert.False(product.IsHidden);
        Assert.Null(product.HiddenReason);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData("bad\0reason")]
    public void Missing_or_invalid_reason_cannot_change_visibility(string? reason)
    {
        Assert.True(ProductText.TryCreate("name", "a", null, out var text));
        var now = DateTimeOffset.UtcNow;
        var product = Product.Create(Guid.NewGuid(), text!, null, now);
        Assert.False(Product.AdminReason(reason));
        Assert.False(product.SetHidden(true, reason!, now.AddMinutes(1)));
        Assert.False(product.IsHidden);
        Assert.Null(product.HiddenReason);
        Assert.Equal(now, product.LastUpdatedAt);
        Assert.False(Product.AdminReason(new string('x', 1001)));
        Assert.True(Product.AdminReason(new string('x', 1000)));
    }
}
