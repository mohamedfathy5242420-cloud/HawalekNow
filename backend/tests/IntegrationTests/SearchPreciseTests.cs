using System.Net;
using System.Net.Http.Json;
using HawalekNow.Application.Modules.Search.Abstractions;
using HawalekNow.Application.Modules.Search.Models;
using HawalekNow.Domain.Modules.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.IntegrationTests;

public sealed class SearchPreciseTests(SqlDatabase database) : IClassFixture<SqlDatabase>
{
    [Fact]
    public async Task Geography_includes_999_and_1000_excludes_1001_and_never_expands_an_empty_radius()
    {
        await using var factory = new IdentityApiFactory(database);
        var seed = await SearchTestData.PreciseAsync(database, factory);
        using var scope = factory.Services.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<ISearchService>();
        var result = await service.SearchAsync(new(Latitude: 0, Longitude: 0), CancellationToken.None);
        Assert.True(result.IsSuccess);
        Assert.Equal(2, result.Value.Items.Length);
        Assert.Equal(seed.Branches[0].Id, result.Value.Items[0].BranchId);
        Assert.Equal(seed.Branches[1].Id, result.Value.Items[1].BranchId);
        Assert.InRange(result.Value.Items[0].DistanceMeters!.Value, 998.999999, 999.000001);
        Assert.InRange(result.Value.Items[1].DistanceMeters!.Value, 999.999999, 1000);
        Assert.DoesNotContain(result.Value.Items, value => value.BranchId == seed.Branches[2].Id);
        Assert.Equal(new decimal[] { 100, 101 }, result.Value.Items.Select(value => value.Price));
        var empty = await service.SearchAsync(new(Latitude: 30, Longitude: 31), CancellationToken.None);
        Assert.True(empty.IsSuccess);
        Assert.Empty(empty.Value.Items);
        Assert.False(empty.Value.HasMore);
    }

    [Fact]
    public async Task Anonymous_HTTP_search_is_bounded_and_stale_index_cannot_expose_hidden_content()
    {
        await using var factory = new IdentityApiFactory(database);
        var seed = await SearchTestData.PreciseAsync(database, factory);
        using var client = factory.CreateHttpsClient();
        using (var response = await client.GetAsync("/api/v1/search/products?latitude=0&longitude=0"))
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var page = await response.Content.ReadFromJsonAsync<SearchPage<ProductSearchResult>>();
            Assert.NotNull(page);
            Assert.Contains(page.Items, value => value.ProductId == seed.Product.Id);
            var json = await response.Content.ReadAsStringAsync();
            Assert.DoesNotContain("rowVersion", json, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("displayKey", json, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("ownerUserId", json, StringComparison.OrdinalIgnoreCase);
        }
        await using (var context = database.CreateContext())
        {
            var product = await context.Set<Product>().SingleAsync(value => value.Id == seed.Product.Id);
            Assert.True(product.SetHidden(true, "Search isolation test", DateTimeOffset.UtcNow));
            await context.SaveChangesAsync();
        }
        using (var response = await client.GetAsync("/api/v1/search/products?latitude=0&longitude=0"))
        {
            var page = await response.Content.ReadFromJsonAsync<SearchPage<ProductSearchResult>>();
            Assert.NotNull(page);
            Assert.DoesNotContain(page.Items, value => value.ProductId == seed.Product.Id);
        }
        foreach (var query in new[] { "latitude=NaN&longitude=0", "latitude=91&longitude=0", "latitude=0", "latitude=0&longitude=0&pageSize=51" })
        {
            using var response = await client.GetAsync("/api/v1/search/products?" + query);
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }
    }
}
