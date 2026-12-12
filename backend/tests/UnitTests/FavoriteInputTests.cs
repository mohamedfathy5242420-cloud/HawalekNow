using HawalekNow.Application.Modules.Favorites.Features.Products.GetProductFavorites;
using HawalekNow.Application.Modules.Favorites.Features.Products.SetProductFavorite;
using HawalekNow.Domain.Modules.Favorites;

namespace HawalekNow.UnitTests;

public sealed class FavoriteInputTests
{
    [Theory]
    [InlineData(1, 1, true)]
    [InlineData(100000, 50, true)]
    [InlineData(0, 20, false)]
    [InlineData(100001, 20, false)]
    [InlineData(1, 0, false)]
    [InlineData(1, 51, false)]
    public void Product_pages_are_bounded(int page, int size, bool valid) =>
        Assert.Equal(valid, new GetProductFavoritesValidator().Validate(new GetProductFavoritesQuery(Guid.NewGuid(), page, size)).IsValid);

    [Fact]
    public void Owner_and_target_are_required()
    {
        Assert.False(new SetProductFavoriteValidator().Validate(new SetProductFavoriteCommand(Guid.Empty, Guid.NewGuid(), true)).IsValid);
        Assert.False(new SetProductFavoriteValidator().Validate(new SetProductFavoriteCommand(Guid.NewGuid(), Guid.Empty, false)).IsValid);
        Assert.False(new GetProductFavoritesValidator().Validate(new GetProductFavoritesQuery(Guid.Empty)).IsValid);
        Assert.Throws<ArgumentException>(() => ProductFavorite.Create(Guid.Empty, Guid.NewGuid(), DateTimeOffset.UtcNow));
        Assert.Throws<ArgumentException>(() => ProductFavorite.Create(Guid.NewGuid(), Guid.Empty, DateTimeOffset.UtcNow));
    }
}
