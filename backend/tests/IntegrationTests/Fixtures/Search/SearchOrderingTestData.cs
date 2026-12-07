using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Infrastructure.Modules.Search;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.IntegrationTests;

public static class SearchOrderingTestData
{
    public static async Task<SearchOrderingSeed> CreateAsync(SqlDatabase database, IdentityApiFactory factory)
    {
        var seed = await SearchTestData.PreciseAsync(database, factory);
        var old = new DateTimeOffset(2000, 1, 1, 0, 0, 0, TimeSpan.Zero);
        var fresh = new DateTimeOffset(2026, 12, 1, 0, 0, 0, TimeSpan.Zero);
        var cases = new[]
        {
            (Label: "A", Name: "cotton", Details: "basic", Branch: 0, Price: 90m, Availability: ProductAvailability.Available, Time: old),
            (Label: "B", Name: "cotton", Details: "basic", Branch: 0, Price: 10m, Availability: ProductAvailability.Limited, Time: fresh),
            (Label: "C", Name: "cotton", Details: "basic", Branch: 0, Price: 1m, Availability: ProductAvailability.Unavailable, Time: fresh),
            (Label: "D", Name: "plain", Details: "cotton", Branch: 0, Price: 5m, Availability: ProductAvailability.Available, Time: fresh),
            (Label: "E", Name: "cotton", Details: "basic", Branch: 1, Price: 100m, Availability: ProductAvailability.Available, Time: fresh),
            (Label: "F", Name: "cotton", Details: "basic", Branch: 0, Price: 90m, Availability: ProductAvailability.Available, Time: fresh.AddDays(1))
        };
        var ids = new Dictionary<string, Guid>();
        await using (var context = database.CreateContext())
        {
            foreach (var item in cases)
            {
                Assert.True(ProductText.TryCreate(item.Name, item.Details, null, out var text));
                var product = Product.Create(seed.Store.Id, text!, seed.Category.Id, item.Time);
                product.AddImage(ProductPublicationTestData.Variant(), ProductPublicationTestData.Variant(), item.Time);
                Assert.True(product.TryPublish(true, new(true, 1, true), item.Time));
                context.Add(product);
                context.Add(ProductListing.Create(product.Id, seed.Store.Id, seed.Branches[item.Branch].Id, item.Price, item.Availability, item.Time));
                ids.Add(item.Label, product.Id);
            }
            await context.SaveChangesAsync();
        }
        using var scope = factory.Services.CreateScope();
        await scope.ServiceProvider.GetRequiredService<SearchProjection>().RefreshAsync(CancellationToken.None);
        await FullTextProbe.WaitAsync(scope.ServiceProvider.GetRequiredService<HawalekNow.Infrastructure.Shared.Persistence.HawalekDbContext>(), "\"cotton\"", 6);
        return new(seed, ids);
    }
}
