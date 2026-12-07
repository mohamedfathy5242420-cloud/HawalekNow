using HawalekNow.Application.Modules.Search.Contracts;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Modules.Search;
using HawalekNow.Infrastructure.Modules.Search;
using HawalekNow.Infrastructure.Shared.Messaging;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.IntegrationTests;

public sealed class SearchProjectionTests(SqlDatabase database) : IClassFixture<SqlDatabase>
{
    [Fact]
    public async Task Refresh_combines_original_fields_references_and_store_and_removes_unpublished_sources()
    {
        await using var factory = new IdentityApiFactory(database);
        var seed = await ProductPublicationTestData.CreateAsync(database, factory);
        await using (var context = database.CreateContext())
        {
            var product = await context.Set<Product>().Include(value => value.Images).SingleAsync(value => value.Id == seed.Product.Id);
            Assert.True(ProductText.TryCreate("إسم أصلي T-Shirt", "تفاصيل قطن", "ملاحظات ١٢", out var text));
            product.Update(text!, seed.Category.Id, DateTimeOffset.UtcNow);
            Assert.True(product.TryPublish(true, new(true, 1, true), DateTimeOffset.UtcNow));
            await context.SaveChangesAsync();
        }
        using (var scope = factory.Services.CreateScope())
        {
            await scope.ServiceProvider.GetRequiredService<SearchProjection>().RefreshAsync(CancellationToken.None);
            var context = scope.ServiceProvider.GetRequiredService<HawalekDbContext>();
            var document = await context.Set<SearchDocument>().SingleAsync(value => value.Kind == "Product" && value.SourceId == seed.Product.Id);
            Assert.Equal("اسم اصلي t shirt", document.NameText);
            Assert.Contains("تفاصيل قطن ملاحظات 12", document.SearchText);
            Assert.Contains("تصنيف", document.SearchText);
            Assert.Contains(SearchText.Normalize(seed.Store.Name), document.SearchText);
            var original = await context.Set<Product>().SingleAsync(value => value.Id == seed.Product.Id);
            Assert.Equal("إسم أصلي T-Shirt", original.Name);
            var count = await context.Set<SearchDocument>().CountAsync();
            await scope.ServiceProvider.GetRequiredService<SearchProjection>().RefreshAsync(CancellationToken.None);
            Assert.Equal(count, await context.Set<SearchDocument>().CountAsync());
            original.MoveToDraft(DateTimeOffset.UtcNow);
            await context.SaveChangesAsync();
            Assert.Contains(await context.Set<OutboxMessage>().ToArrayAsync(), value => value.Kind == SearchRefreshMessage.Kind);
        }
        using (var scope = factory.Services.CreateScope())
        {
            await scope.ServiceProvider.GetRequiredService<SearchProjection>().RefreshAsync(CancellationToken.None);
            Assert.False(await scope.ServiceProvider.GetRequiredService<HawalekDbContext>().Set<SearchDocument>().AnyAsync(value => value.Kind == "Product" && value.SourceId == seed.Product.Id));
        }
    }

    [Fact]
    public async Task Source_and_encrypted_refresh_intent_rollback_together()
    {
        await using var factory = new IdentityApiFactory(database);
        var seed = await ProductPublicationTestData.CreateAsync(database, factory);
        int initial;
        using (var scope = factory.Services.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<HawalekDbContext>();
            initial = await context.Set<OutboxMessage>().CountAsync(value => value.Kind == SearchRefreshMessage.Kind);
            await using var transaction = await context.BeginAsync();
            var product = await context.Set<Product>().SingleAsync(value => value.Id == seed.Product.Id);
            Assert.True(ProductText.TryCreate("rollback indexed name", product.Details, product.Notes, out var text));
            product.Update(text!, product.CategoryId, DateTimeOffset.UtcNow.AddDays(1));
            await context.SaveChangesAsync();
            var message = await context.Set<OutboxMessage>().Where(value => value.Kind == SearchRefreshMessage.Kind).OrderByDescending(value => value.CreatedAt).FirstAsync();
            Assert.StartsWith("v1.", message.ProtectedPayload);
            Assert.Equal(initial + 1, await context.Set<OutboxMessage>().CountAsync(value => value.Kind == SearchRefreshMessage.Kind));
        }
        await using var verify = database.CreateContext();
        Assert.Equal(initial, await verify.Set<OutboxMessage>().CountAsync(value => value.Kind == SearchRefreshMessage.Kind));
        Assert.Equal(seed.Product.LastUpdatedAt, (await verify.Set<Product>().SingleAsync(value => value.Id == seed.Product.Id)).LastUpdatedAt);
        Assert.Equal(seed.Product.Name, (await verify.Set<Product>().SingleAsync(value => value.Id == seed.Product.Id)).Name);
    }
}
