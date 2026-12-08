using System.Diagnostics;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Modules.Merchants;
using HawalekNow.Infrastructure.Modules.Search;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.IntegrationTests;

public static class SearchPerformanceTestData
{
    public static async Task<SearchPerformanceSeed> CreateAsync(SqlDatabase database, IdentityApiFactory factory)
    {
        var seed = await SearchTestData.PreciseAsync(database, factory);
        var branches = seed.Branches.ToList();
        await using (var context = database.CreateContext())
        {
            for (var index = 3; index < 100; index++)
            {
                var longitude = (index % 2 == 0 ? 500 : 1500) / 111319.49079327357;
                Assert.True(BranchDetails.TryCreate("PickupPoint", "Benchmark " + index, "Synthetic public pickup point",
                    seed.Branches[0].GovernorateId, seed.Branches[0].CityId, seed.Branches[0].AreaId, 0, longitude,
                    null, null, true, out var details));
                var branch = MerchantBranch.Create(seed.Store.Id, details!, WeeklyHours.AllClosed);
                branches.Add(branch);
                context.Add(branch);
            }
            await context.SaveChangesAsync();
            context.ChangeTracker.Clear();
            var baseline = new DateTimeOffset(2026, 12, 1, 0, 0, 0, TimeSpan.Zero);
            for (var index = 1; index < 1000; index++)
            {
                var now = baseline.AddSeconds(index);
                Assert.True(ProductText.TryCreate($"cotton item {index:0000}", "cotton textile sample", null, out var text));
                var product = Product.Create(seed.Store.Id, text!, seed.Category.Id, now);
                product.AddImage(ProductPublicationTestData.Variant(), ProductPublicationTestData.Variant(), now);
                Assert.True(product.TryPublish(true, new(true, 3, true), now));
                context.Add(product);
                for (var place = 0; place < 3; place++)
                {
                    var branch = branches[(index * 3 + place) % branches.Count];
                    context.Add(ProductListing.Create(product.Id, seed.Store.Id, branch.Id, 100 + place * 10 + index % 9,
                        (ProductAvailability)(1 + (index + place) % 3), now));
                }
                if (index % 200 == 0)
                {
                    await context.SaveChangesAsync();
                    context.ChangeTracker.Clear();
                }
            }
            await context.SaveChangesAsync();
            Assert.Equal(1000, await context.Set<Product>().CountAsync());
            Assert.Equal(3000, await context.Set<ProductListing>().CountAsync());
            Assert.Equal(100, await context.Set<MerchantBranch>().CountAsync());
        }
        using var scope = factory.Services.CreateScope();
        var timer = Stopwatch.StartNew();
        await scope.ServiceProvider.GetRequiredService<SearchProjection>().RefreshAsync(CancellationToken.None);
        timer.Stop();
        var projectionMilliseconds = timer.Elapsed.TotalMilliseconds;
        timer.Restart();
        await FullTextProbe.WaitAsync(scope.ServiceProvider.GetRequiredService<HawalekDbContext>(), "\"cotton\"", 999);
        timer.Stop();
        return new(seed, 1000, 3000, 100, projectionMilliseconds, timer.Elapsed.TotalMilliseconds);
    }
}
