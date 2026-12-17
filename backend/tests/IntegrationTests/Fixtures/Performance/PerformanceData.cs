using System.Security.Cryptography;
using HawalekNow.Domain.Modules.Analytics;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Modules.Identity;
using HawalekNow.Domain.Modules.Merchants;
using HawalekNow.Domain.Modules.Search;
using HawalekNow.Infrastructure.Modules.Search;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.IntegrationTests.Fixtures.Performance;

public static class PerformanceData
{
    public static async Task<PerformanceDataset> CreateAsync(SqlDatabase database, IdentityApiFactory factory)
    {
        var admin = await MerchantTestAccounts.CreateAsync(factory, AccountType.Admin);
        var customer = await MerchantTestAccounts.CreateAsync(factory, AccountType.Customer);
        var owners = new List<MerchantTestAccount>();
        for (var index = 0; index < 12; index++)
            owners.Add(await MerchantTestAccounts.CreateAsync(factory, AccountType.Merchant));
        var areas = new[] { await BranchTestData.PathAsync(database), await BranchTestData.PathAsync(database) };
        await using var context = database.CreateContext();
        await context.Database.ExecuteSqlRawAsync("ALTER DATABASE SCOPED CONFIGURATION SET LAST_QUERY_PLAN_STATS = ON");
        var names = new[] { "perfphone", "perfchair", "perfshirt" };
        var aliases = new[] { "handset", "seating", "garment" };
        var activities = names.Select((name, index) => Activity.Create("نشاط أداء " + index, name + " activity")).ToArray();
        var categories = activities.SelectMany((activity, index) => Enumerable.Range(0, 2)
            .Select(child => Category.Create(activity.Id, null, $"تصنيف أداء {index} {child}", $"{names[index]} category {child}"))).ToArray();
        context.AddRange(activities);
        context.AddRange(categories);
        for (var index = 0; index < names.Length; index++)
        {
            var group = SynonymGroup.Create("مرادف أداء " + index, "Performance synonym " + index, true);
            context.Add(group);
            context.AddRange(SynonymTerm.Create(group.Id, names[index]), SynonymTerm.Create(group.Id, aliases[index]));
        }
        var stores = new List<Store>();
        var products = new List<Product>();
        var branches = new List<MerchantBranch>();
        var now = DateTimeOffset.UtcNow;
        for (var storeIndex = 0; storeIndex < owners.Count; storeIndex++)
        {
            var owner = owners[storeIndex];
            var profile = await context.Set<MerchantAccount>().SingleAsync(value => value.Id == owner.ProfileId);
            Assert.True(profile.TryReview(MerchantApprovalStatus.Approved));
            profile.RecordReview(admin.Id, "Synthetic performance fixture", now);
            Assert.True(StoreDetails.TryCreate("Performance store " + storeIndex, "+201012345678", null, null, null, null, out var details));
            var activity = storeIndex % 3;
            var store = Store.Create(owner.ProfileId, activities[activity].Id, details!);
            stores.Add(store);
            context.Add(store);
            var storeBranches = new List<MerchantBranch>();
            for (var branchIndex = 0; branchIndex < 3; branchIndex++)
            {
                var path = areas[(storeIndex + (branchIndex == 2 ? 1 : 0)) % 2];
                var latitude = branchIndex == 2 ? 30.2 : 30.0444 + storeIndex * 0.00001;
                Assert.True(BranchDetails.TryCreate("Branch", $"Branch {storeIndex} {branchIndex}", "Synthetic fixed public address",
                    path.Governorate, path.City, path.Area, latitude, 31.2357, "+201012345678", null, true, out var branchDetails));
                var branch = MerchantBranch.Create(store.Id, branchDetails!, WeeklyHours.AllClosed);
                context.Add(branch);
                branches.Add(branch);
                storeBranches.Add(branch);
            }
            for (var productIndex = 0; productIndex < 25; productIndex++)
            {
                Assert.True(ProductText.TryCreate($"{names[activity]} model {storeIndex} {productIndex}", "Synthetic diverse performance product", null, out var text));
                var product = Product.Create(store.Id, text!, categories[activity * 2 + productIndex % 2].Id, now);
                // Valid image metadata only: image transfer/storage is covered by the real journey, not this latency dataset.
                product.AddImage(ProductPublicationTestData.Variant(), ProductPublicationTestData.Variant(), now);
                Assert.True(product.TryPublish(true, new(true, 3, true), now));
                products.Add(product);
                context.Add(product);
                for (var branchIndex = 0; branchIndex < storeBranches.Count; branchIndex++)
                    context.Add(ProductListing.Create(product.Id, store.Id, storeBranches[branchIndex].Id,
                        100 + storeIndex * 10 + productIndex + branchIndex / 4m,
                        (HawalekNow.Domain.Modules.Catalog.ProductAvailability)(1 + (productIndex + branchIndex) % 3), now));
            }
        }
        await context.SaveChangesAsync();
        for (var index = 0; index < 12000; index++)
        {
            var product = products[index % products.Count];
            var kind = (index % 4) switch
            {
                0 => AnalyticsEventKind.ProductView,
                1 => AnalyticsEventKind.Phone,
                2 => AnalyticsEventKind.WhatsApp,
                _ => AnalyticsEventKind.SearchImpression
            };
            context.Add(AnalyticsEvent.Capture(Guid.NewGuid(), Convert.ToHexString(RandomNumberGenerator.GetBytes(32)),
                index % 2 == 0, kind, AnalyticsTargetKind.Product, product.Id, product.StoreId, now.AddSeconds(-index)));
        }
        await context.SaveChangesAsync();
        Assert.Equal(12, await context.Set<Store>().CountAsync());
        Assert.Equal(36, await context.Set<MerchantBranch>().CountAsync());
        Assert.Equal(300, await context.Set<Product>().CountAsync());
        Assert.Equal(900, await context.Set<ProductListing>().CountAsync());
        Assert.Equal(12000, await context.Set<AnalyticsEvent>().CountAsync());
        using var scope = factory.Services.CreateScope();
        await scope.ServiceProvider.GetRequiredService<SearchProjection>().RefreshAsync(default);
        var deadline = DateTimeOffset.UtcNow.AddSeconds(120);
        while (await context.Database.SqlQueryRaw<int>("""
            SELECT COUNT(*) AS [Value] FROM search.Documents AS d
            INNER JOIN CONTAINSTABLE(search.Documents, (NameText,SearchText), N'"PERFPHONE"') AS ft ON ft.[KEY]=d.Id
            WHERE d.Kind=N'Product'
            """).SingleAsync() != 100)
        {
            Assert.True(DateTimeOffset.UtcNow < deadline, "Full-text readiness exceeded the declared 120-second setup budget.");
            await Task.Delay(500);
        }
        return new(owners.ToArray(), admin, customer, stores.ToArray(), products.ToArray(), branches.ToArray(), categories, areas);
    }
}
