using HawalekNow.Domain.Modules.Catalog;

namespace HawalekNow.UnitTests;

public sealed class ProductListingTests
{
    [Theory]
    [InlineData(ProductAvailability.Available)]
    [InlineData(ProductAvailability.Limited)]
    [InlineData(ProductAvailability.Unavailable)]
    public void Each_branch_keeps_its_own_price_availability_and_timestamp(ProductAvailability availability)
    {
        var product = Guid.NewGuid();
        var store = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;
        var first = ProductListing.Create(product, store, Guid.NewGuid(), 25.50m, availability, now);
        var second = ProductListing.Create(product, store, Guid.NewGuid(), 30, ProductAvailability.Unavailable, now);
        first.Update(20, ProductAvailability.Limited, now.AddHours(1));
        Assert.Equal(20, first.Price);
        Assert.Equal(ProductAvailability.Limited, first.Availability);
        Assert.Equal(now.AddHours(1), first.LastUpdatedAt);
        Assert.Equal(30, second.Price);
        Assert.Equal(ProductAvailability.Unavailable, second.Availability);
        Assert.Equal(now, second.LastUpdatedAt);
    }

    [Fact]
    public void Price_is_required_nonnegative_and_exact_to_SQL_precision_and_failed_update_is_atomic()
    {
        var now = DateTimeOffset.UtcNow;
        var listing = ProductListing.Create(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), 0, ProductAvailability.Available, now);
        foreach (var price in new[]
        {
            -0.01m,
            1.001m,
            10000000000000000m
        }

        )
            Assert.Throws<ArgumentOutOfRangeException>(() => listing.Update(price, ProductAvailability.Unavailable, now.AddDays(1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => listing.Update(10, (ProductAvailability)0, now.AddDays(1)));
        Assert.Equal(0, listing.Price);
        Assert.Equal(ProductAvailability.Available, listing.Availability);
        Assert.Equal(now, listing.LastUpdatedAt);
        listing.Update(9999999999999999.99m, ProductAvailability.Limited, now);
        Assert.Equal(9999999999999999.99m, listing.Price);
    }

    [Fact]
    public void References_cannot_be_empty()
    {
        var id = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;
        Assert.Throws<ArgumentException>(() => ProductListing.Create(Guid.Empty, id, id, 1, ProductAvailability.Available, now));
        Assert.Throws<ArgumentException>(() => ProductListing.Create(id, Guid.Empty, id, 1, ProductAvailability.Available, now));
        Assert.Throws<ArgumentException>(() => ProductListing.Create(id, id, Guid.Empty, 1, ProductAvailability.Available, now));
    }
}
