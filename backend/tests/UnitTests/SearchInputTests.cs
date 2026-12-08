using HawalekNow.Application.Modules.Search.Models;
using HawalekNow.Application.Modules.Search.Validation;

namespace HawalekNow.UnitTests;

public sealed class SearchInputTests
{
    [Fact]
    public void Precise_scope_requires_both_finite_coordinates_and_bounded_pages()
    {
        Assert.True(SearchInput.Valid(new(Latitude: 30, Longitude: 31)));
        Assert.True(SearchInput.Valid(new(Latitude: 0, Longitude: 0, PageSize: 50)));
        Assert.False(SearchInput.Valid(new(Latitude: double.NaN, Longitude: 31)));
        Assert.False(SearchInput.Valid(new(Latitude: 30, Longitude: double.PositiveInfinity)));
        Assert.False(SearchInput.Valid(new(Latitude: 91, Longitude: 31)));
        Assert.False(SearchInput.Valid(new(Latitude: 30)));
        Assert.False(SearchInput.Valid(new(Latitude: 30, Longitude: 31, PageSize: 51)));
        Assert.False(SearchInput.Valid(new(Latitude: 30, Longitude: 31, AreaId: Guid.NewGuid())));
    }

    [Fact]
    public void Manual_scope_requires_one_area_has_no_coordinates_and_rejects_nearest_sort()
    {
        Assert.True(SearchInput.Valid(new(AreaId: Guid.NewGuid())));
        Assert.False(SearchInput.Valid(new(AreaId: Guid.Empty)));
        Assert.False(SearchInput.Valid(new(AreaId: Guid.NewGuid(), Sort: "Nearest")));
        Assert.False(SearchInput.Valid(new(AreaId: Guid.NewGuid(), Latitude: 0)));
        Assert.False(SearchInput.Valid(new()));
    }
}
