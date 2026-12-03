using HawalekNow.Application.Modules.Catalog.Features.Products.CreateProduct;
using HawalekNow.Application.Modules.Catalog.Features.Products.SaveProductListing;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Modules.Catalog.Validation;

namespace HawalekNow.UnitTests;

public sealed class ProductRequestTests
{
    private static readonly string Version = Convert.ToBase64String(new byte[8]);
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("not-base64!!")]
    [InlineData("AAAAAAAAAAA= ")]
    [InlineData("AAAA")]
    public void Mutation_rejects_missing_noncanonical_or_wrong_length_versions(string? version) => Assert.False(ProductInput.Version(version));
    [Theory]
    [InlineData(null, "Available", false)]
    [InlineData("0", "Available", true)]
    [InlineData("12.50", "Limited", true)]
    [InlineData("1.001", "Available", false)]
    [InlineData("-1", "Unavailable", false)]
    [InlineData("10", "1", false)]
    [InlineData("10", "unknown", false)]
    public async Task Listing_validation_distinguishes_missing_price_zero_and_invalid_availability(string? price, string availability, bool valid)
    {
        var value = new ProductListingWrite(Version, price is null ? null : decimal.Parse(price, System.Globalization.CultureInfo.InvariantCulture), availability);
        var result = await new SaveProductListingValidator().ValidateAsync(new SaveProductListingCommand(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), value));
        Assert.Equal(valid, result.IsValid);
    }

    [Fact]
    public async Task Draft_commands_accept_single_character_details_and_reject_empty_references_or_required_text()
    {
        var validator = new CreateProductValidator();
        var actor = Guid.NewGuid();
        var store = Guid.NewGuid();
        Assert.True((await validator.ValidateAsync(new CreateProductCommand(actor, store, new("منتج", "س")))).IsValid);
        Assert.False((await validator.ValidateAsync(new CreateProductCommand(Guid.Empty, store, new("منتج", "س")))).IsValid);
        Assert.False((await validator.ValidateAsync(new CreateProductCommand(actor, store, new("منتج", " ")))).IsValid);
        Assert.False((await validator.ValidateAsync(new CreateProductCommand(actor, store, new("منتج", "س", CategoryId: Guid.Empty)))).IsValid);
    }
}
