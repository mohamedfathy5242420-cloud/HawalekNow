using HawalekNow.Application.Modules.Search.Abstractions;
using HawalekNow.Application.Modules.Search.Models;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Modules.Search;
using HawalekNow.Infrastructure.Modules.Search;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.IntegrationTests;

public sealed class SearchLiveEligibilityTests(SqlDatabase database) : IClassFixture<SqlDatabase>
{
    [Theory]
    [InlineData("Draft")]
    [InlineData("Trash")]
    [InlineData("HiddenProduct")]
    [InlineData("Purge")]
    [InlineData("NoImages")]
    [InlineData("NoListings")]
    [InlineData("StoreHidden")]
    [InlineData("StoreSuspended")]
    [InlineData("MerchantSuspended")]
    [InlineData("MerchantPending")]
    [InlineData("IdentitySuspended")]
    [InlineData("CategoryInactive")]
    [InlineData("AncestorInactive")]
    [InlineData("ActivityInactive")]
    [InlineData("AreaInactive")]
    [InlineData("CityInactive")]
    [InlineData("GovernorateInactive")]
    public async Task Stale_projection_cannot_override_current_source_eligibility(string change)
    {
        await using var factory = new IdentityApiFactory(database);
        var seed = await SearchTestData.PreciseAsync(database, factory);
        Guid? parentId = null;
        if (change == "AncestorInactive")
        {
            await using var context = database.CreateContext();
            var parent = Category.Create(seed.Store.ActivityId, null, "أصل التصنيف", "Parent category");
            context.Add(parent);
            (await context.Set<Category>().SingleAsync(value => value.Id == seed.Category.Id)).SetParent(parent.Id);
            await context.SaveChangesAsync();
            parentId = parent.Id;
            using var refresh = factory.Services.CreateScope();
            await refresh.ServiceProvider.GetRequiredService<SearchProjection>().RefreshAsync(CancellationToken.None);
        }
        var options = new SearchOptions(Latitude: 0, Longitude: 0, CategoryId: seed.Category.Id);
        using (var before = factory.Services.CreateScope())
        {
            var found = await before.ServiceProvider.GetRequiredService<ISearchService>().SearchAsync(options, CancellationToken.None);
            Assert.True(found.IsSuccess);
            Assert.Equal(2, found.Value.Items.Length);
        }
        // Direct fixture writes intentionally bypass the change interceptor, simulating delayed indexing.
        await SearchEligibilityTestData.MutateAsync(database, seed, change, parentId);
        using var after = factory.Services.CreateScope();
        var read = after.ServiceProvider.GetRequiredService<HawalekDbContext>();
        Assert.True(await read.Set<SearchDocument>().AnyAsync(value => value.Kind == "Product" && value.SourceId == seed.Product.Id));
        var result = await after.ServiceProvider.GetRequiredService<ISearchService>().SearchAsync(options, CancellationToken.None);
        Assert.True(result.IsSuccess);
        Assert.Empty(result.Value.Items);
        Assert.False(result.Value.HasMore);
    }
}
