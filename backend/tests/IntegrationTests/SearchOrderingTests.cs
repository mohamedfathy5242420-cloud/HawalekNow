using HawalekNow.Application.Modules.Search.Abstractions;
using HawalekNow.Application.Modules.Search.Models;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.IntegrationTests;

public sealed class SearchOrderingTests(SqlDatabase database) : IClassFixture<SqlDatabase>
{
    [Fact]
    public async Task Sql_order_preserves_name_distance_availability_freshness_and_price_priorities_with_unavailable_last()
    {
        await using var factory = new IdentityApiFactory(database);
        var seed = await SearchOrderingTestData.CreateAsync(database, factory);
        var orders = new Dictionary<string, string[]>
        {
            ["Relevance"] = ["F", "A", "B", "E", "D", "C"],
            ["Nearest"] = ["F", "A", "B", "D", "E", "C"],
            ["PriceAscending"] = ["D", "B", "F", "A", "E", "C"],
            ["PriceDescending"] = ["E", "F", "A", "B", "D", "C"]
        };
        foreach (var order in orders)
        {
            using var scope = factory.Services.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<ISearchService>();
            var options = new SearchOptions("cotton", 0, 0, Sort: order.Key, CategoryId: seed.Source.Category.Id);
            var result = await service.SearchAsync(options, CancellationToken.None);
            Assert.True(result.IsSuccess);
            Assert.Equal(order.Value.Select(value => seed.ProductIds[value]), result.Value.Items.Select(value => value.ProductId));
            Assert.Equal("Unavailable", result.Value.Items[^1].Availability);
            Assert.Contains(result.Value.Items, value => value.LastUpdatedAt.Year == 2000);
        }
        // Fixture branches use AllClosed. No current-hours or update-age visibility filter exists.
        Assert.All(seed.Source.Branches, branch => Assert.All(branch.Hours.Days, day => Assert.True(day.Closed)));
    }
}
