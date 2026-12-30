using System.Net;
using System.Net.Http.Json;
using HawalekNow.Application.Modules.Favorites.Abstractions;
using HawalekNow.Application.Modules.Favorites.Models;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Modules.Favorites;
using HawalekNow.Domain.Modules.Identity;
using HawalekNow.Infrastructure.Modules.Identity;
using HawalekNow.Infrastructure.Shared.Persistence;
using HawalekNow.IntegrationTests.Fixtures.Favorites;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.IntegrationTests;

public sealed class ProductFavoriteTests(SqlDatabase database) : IClassFixture<SqlDatabase>
{
    [Fact]
    public async Task Repeated_save_remove_and_parallel_saves_have_one_effect_and_preserve_timestamp()
    {
        await using var factory = new IdentityApiFactory(database);
        var setup = await ProductPublicationTestData.CreateAsync(database, factory);
        await using (var context = database.CreateContext())
            Assert.True((await ProductPublicationTestData.Service(context).PublishAsync(setup.Owner.Id, setup.Product.Id,
                ProductPublicationTestData.Version(setup.Product), default)).IsSuccess);
        var customer = await MerchantTestAccounts.CreateAsync(factory, AccountType.Customer);
        var calls = await Task.WhenAll(Enumerable.Range(0, 6).Select(async _ =>
        {
            await using var scope = factory.Services.CreateAsyncScope();
            return await scope.ServiceProvider.GetRequiredService<IFavoriteService>().SetProductAsync(customer.Id, setup.Product.Id, true, default);
        }));
        Assert.All(calls, value => Assert.True(value.IsSuccess));
        await using var verify = database.CreateContext();
        var favorite = await verify.Set<ProductFavorite>().AsNoTracking().SingleAsync(value => value.OwnerId == customer.Id);
        await using var serviceScope = factory.Services.CreateAsyncScope();
        var service = serviceScope.ServiceProvider.GetRequiredService<IFavoriteService>();
        Assert.True((await service.SetProductAsync(customer.Id, setup.Product.Id, true, default)).IsSuccess);
        Assert.Equal(favorite.SavedAt, (await verify.Set<ProductFavorite>().AsNoTracking().SingleAsync(value => value.OwnerId == customer.Id)).SavedAt);
        Assert.True((await service.SetProductAsync(customer.Id, setup.Product.Id, false, default)).IsSuccess);
        Assert.True((await service.SetProductAsync(customer.Id, setup.Product.Id, false, default)).IsSuccess);
        Assert.False(await verify.Set<ProductFavorite>().AnyAsync(value => value.OwnerId == customer.Id));
    }

    [Fact]
    public async Task HTTP_uses_session_owner_and_hides_unavailable_content_without_disclosing_private_details()
    {
        await using var factory = new IdentityApiFactory(database);
        var setup = await ProductPublicationTestData.CreateAsync(database, factory);
        await using (var context = database.CreateContext())
            Assert.True((await ProductPublicationTestData.Service(context).PublishAsync(setup.Owner.Id, setup.Product.Id,
                ProductPublicationTestData.Version(setup.Product), default)).IsSuccess);
        var first = await MerchantTestAccounts.CreateAsync(factory, AccountType.Customer);
        var second = await MerchantTestAccounts.CreateAsync(factory, AccountType.Customer);
        using var client = factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(client, first);
        var route = $"/api/v1/me/favorites/products/{setup.Product.Id}?userId={second.Id}";
        using var saved = await FavoriteTestRequests.SaveAsync(client, route);
        Assert.Equal(HttpStatusCode.NoContent, saved.StatusCode);
        var page = (await client.GetFromJsonAsync<FavoritePage>("/api/v1/me/favorites/products?pageSize=1"))!;
        Assert.Equal(setup.Product.Name, Assert.Single(page.Items).Name);
        await using (var context = database.CreateContext())
        {
            Assert.True((await context.Set<Product>().SingleAsync(value => value.Id == setup.Product.Id)).SetHidden(true, "private-admin-reason", DateTimeOffset.UtcNow));
            await context.SaveChangesAsync();
        }
        page = (await client.GetFromJsonAsync<FavoritePage>("/api/v1/me/favorites/products"))!;
        Assert.False(Assert.Single(page.Items).Available);
        Assert.Null(page.Items[0].Name);
        using var other = factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(other, second);
        Assert.Empty((await other.GetFromJsonAsync<FavoritePage>($"/api/v1/me/favorites/products?userId={first.Id}"))!.Items);
        using var removed = await client.DeleteBrowserAsync(route);
        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
    }

    [Fact]
    public async Task Paging_and_live_authorization_apply_to_direct_services_and_validation_shape_stays_generic()
    {
        await using var factory = new IdentityApiFactory(database);
        var customer = await MerchantTestAccounts.CreateAsync(factory, AccountType.Customer);
        var merchant = await MerchantTestAccounts.CreateAsync(factory, AccountType.Merchant, false);
        await using (var context = database.CreateContext())
        {
            context.AddRange(Enumerable.Range(0, 3).Select(_ => ProductFavorite.Create(customer.Id, Guid.NewGuid(), DateTimeOffset.UtcNow)));
            await context.SaveChangesAsync();
        }
        await using var scope = factory.Services.CreateAsyncScope();
        var service = scope.ServiceProvider.GetRequiredService<IFavoriteService>();
        var first = (await service.ProductsAsync(customer.Id, 1, 2, default)).Value;
        var second = (await service.ProductsAsync(customer.Id, 2, 2, default)).Value;
        Assert.Equal(2, first.Items.Length);
        Assert.True(first.HasMore);
        Assert.Single(second.Items);
        Assert.False(second.HasMore);
        Assert.Empty(first.Items.Select(value => value.TargetId).Intersect(second.Items.Select(value => value.TargetId)));
        Assert.Equal(ErrorKind.Forbidden, (await service.ProductsAsync(merchant.Id, 1, 20, default)).Error!.Kind);
        Assert.Equal(ErrorKind.Forbidden, (await service.SetProductAsync(merchant.Id, Guid.NewGuid(), true, default)).Error!.Kind);
        Assert.Equal(ErrorKind.NotFound, (await service.SetProductAsync(customer.Id, Guid.NewGuid(), true, default)).Error!.Kind);
        using var client = factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(client, customer);
        using var invalid = await client.GetAsync("/api/v1/me/favorites/products?pageSize=51");
        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
        Assert.DoesNotContain("\"errors\"", await invalid.Content.ReadAsStringAsync());
        using var csrf = await client.PutAsync("/api/v1/me/favorites/products/" + Guid.NewGuid(), null);
        Assert.Equal(HttpStatusCode.BadRequest, csrf.StatusCode);
    }

    [Fact]
    public async Task Unconfirmed_customer_can_save_list_and_remove_products_and_stores_until_access_ends()
    {
        await using var factory = new IdentityApiFactory(database);
        var setup = await ProductPublicationTestData.CreateAsync(database, factory);
        await using (var context = database.CreateContext())
            Assert.True((await ProductPublicationTestData.Service(context).PublishAsync(setup.Owner.Id, setup.Product.Id,
                ProductPublicationTestData.Version(setup.Product), default)).IsSuccess);
        var customer = await MerchantTestAccounts.CreateAsync(factory, AccountType.Customer, false);
        using var client = factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(client, customer);
        foreach (var (kind, target) in new[] { ("products", setup.Product.Id), ("stores", setup.Store.Id) })
        {
            var list = "/api/v1/me/favorites/" + kind;
            using var saved = await FavoriteTestRequests.SaveAsync(client, $"{list}/{target}");
            Assert.Equal(HttpStatusCode.NoContent, saved.StatusCode);
            Assert.Equal(target, Assert.Single((await client.GetFromJsonAsync<FavoritePage>(list))!.Items).TargetId);
            using var removed = await client.DeleteBrowserAsync($"{list}/{target}");
            Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
            Assert.Empty((await client.GetFromJsonAsync<FavoritePage>(list))!.Items);
        }
        await using (var context = database.CreateContext())
        {
            var account = await context.Set<ApplicationUser>().SingleAsync(value => value.Id == customer.Id);
            Assert.False(account.EmailConfirmed);
            account.MarkDeleted();
            await context.SaveChangesAsync();
        }
        using var ended = await client.GetAsync("/api/v1/me/favorites/products");
        Assert.Equal(HttpStatusCode.Unauthorized, ended.StatusCode);
        await using var scope = factory.Services.CreateAsyncScope();
        var service = scope.ServiceProvider.GetRequiredService<IFavoriteService>();
        Assert.Equal(ErrorKind.Forbidden, (await service.SetProductAsync(customer.Id, setup.Product.Id, true, default)).Error!.Kind);
    }

    [Theory]
    [InlineData("guest", 401)]
    [InlineData("merchant", 403)]
    [InlineData("admin", 403)]
    public async Task Customer_policy_protects_all_routes(string principal, int expected)
    {
        await using var factory = new IdentityApiFactory(database);
        using var client = factory.CreateHttpsClient();
        if (principal != "guest")
            await MerchantTestAccounts.LoginAsync(client, await MerchantTestAccounts.CreateAsync(factory,
                principal == "admin" ? AccountType.Admin : AccountType.Merchant));
        using var response = await client.GetAsync("/api/v1/me/favorites/products");
        Assert.Equal(expected, (int)response.StatusCode);
    }
}
