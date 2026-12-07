using System.Net;
using System.Net.Http.Json;
using HawalekNow.Application.Modules.Search.Models;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.IntegrationTests;

public sealed class SearchManualAreaTests(SqlDatabase database) : IClassFixture<SqlDatabase>
{
    [Fact]
    public async Task Selected_area_limits_branches_omits_meters_rejects_nearest_and_preserves_text_when_area_changes()
    {
        await using var factory = new IdentityApiFactory(database);
        var seed = await SearchTestData.PreciseAsync(database, factory);
        var other = await BranchTestData.PathAsync(database);
        await using (var context = database.CreateContext())
        {
            await context.Database.ExecuteSqlInterpolatedAsync($"UPDATE merchants.Branches SET AreaId={other.Area},CityId={other.City},GovernorateId={other.Governorate} WHERE Id={seed.Branches[2].Id}");
            await FullTextProbe.WaitAsync(context, "\"منتج\"", 1);
        }
        using var client = factory.CreateHttpsClient();
        var text = Uri.EscapeDataString("منتج");
        using (var response = await client.GetAsync($"/api/v1/search/products?areaId={seed.Branches[0].AreaId}&text={text}&sort=Relevance"))
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var page = await response.Content.ReadFromJsonAsync<SearchPage<ProductSearchResult>>();
            Assert.NotNull(page);
            Assert.Equal(2, page.Items.Length);
            Assert.All(page.Items, value =>
            {
                Assert.Equal(seed.Branches[0].AreaId, value.AreaId);
                Assert.Null(value.DistanceMeters);
            });
            Assert.DoesNotContain("distanceMeters", await response.Content.ReadAsStringAsync(), StringComparison.OrdinalIgnoreCase);
        }
        using (var changed = await client.GetAsync($"/api/v1/search/products?areaId={other.Area}&text={text}&sort=Relevance"))
        {
            var page = await changed.Content.ReadFromJsonAsync<SearchPage<ProductSearchResult>>();
            Assert.NotNull(page);
            Assert.Equal(seed.Branches[2].Id, Assert.Single(page.Items).BranchId);
            Assert.Null(page.Items[0].DistanceMeters);
        }
        using (var nearest = await client.GetAsync($"/api/v1/search/products?areaId={other.Area}&sort=Nearest"))
            Assert.Equal(HttpStatusCode.BadRequest, nearest.StatusCode);
        using (var ambiguous = await client.GetAsync($"/api/v1/search/products?areaId={other.Area}&latitude=0&longitude=0"))
            Assert.Equal(HttpStatusCode.BadRequest, ambiguous.StatusCode);
    }
}
