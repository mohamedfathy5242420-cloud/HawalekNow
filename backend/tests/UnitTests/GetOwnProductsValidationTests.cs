using HawalekNow.Application.Modules.Catalog.Features.Products.GetOwnProducts;

namespace HawalekNow.UnitTests;

public sealed class GetOwnProductsValidationTests
{
    [Theory]
    [InlineData(1, 1, true)]
    [InlineData(100000, 50, true)]
    [InlineData(0, 20, false)]
    [InlineData(100001, 20, false)]
    [InlineData(1, 0, false)]
    [InlineData(1, 51, false)]
    public void Owner_list_uses_existing_page_limits(int page, int pageSize, bool valid)
    {
        var validator = new GetOwnProductsValidator();
        var result = validator.Validate(new GetOwnProductsQuery(Guid.NewGuid(), Guid.NewGuid(), page, pageSize));
        Assert.Equal(valid, result.IsValid);
    }

    [Fact]
    public void Owner_and_store_are_required()
    {
        var validator = new GetOwnProductsValidator();
        Assert.False(validator.Validate(new GetOwnProductsQuery(Guid.Empty, Guid.NewGuid())).IsValid);
        Assert.False(validator.Validate(new GetOwnProductsQuery(Guid.NewGuid(), Guid.Empty)).IsValid);
    }
}
