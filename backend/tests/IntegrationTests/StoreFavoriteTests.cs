using System.Net;
using System.Net.Http.Json;
using HawalekNow.Application.Modules.Favorites.Abstractions;
using HawalekNow.Application.Modules.Favorites.Models;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Domain.Modules.Favorites;
using HawalekNow.Domain.Modules.Identity;
using HawalekNow.Domain.Modules.Merchants;
using HawalekNow.IntegrationTests.Fixtures.Favorites;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.IntegrationTests;

public sealed class StoreFavoriteTests(SqlDatabase database) : IClassFixture<SqlDatabase>
{
    [Fact]
    public async Task Concurrent_repeated_store_saves_and_removals_are_idempotent_and_lists_stay_independent()
    {
        await using var factory = new IdentityApiFactory(database);
        var setup = await ProductPublicationTestData.CreateAsync(database, factory);
        var customer = await MerchantTestAccounts.CreateAsync(factory, AccountType.Customer);
        var results = await Task.WhenAll(Enumerable.Range(0, 6).Select(async _ =>
        {
            await using var scope = factory.Services.CreateAsyncScope();
            return await scope.ServiceProvider.GetRequiredService<IFavoriteService>().SetStoreAsync(customer.Id, setup.Store.Id, true, default);
        }));
        Assert.All(results, value => Assert.True(value.IsSuccess));
        await using var scope = factory.Services.CreateAsyncScope();
        var service = scope.ServiceProvider.GetRequiredService<IFavoriteService>();
        Assert.Single((await service.StoresAsync(customer.Id, 1, 20, default)).Value.Items);
        Assert.Empty((await service.ProductsAsync(customer.Id, 1, 20, default)).Value.Items);
        Assert.Equal(ErrorKind.NotFound, (await service.SetStoreAsync(customer.Id, setup.Product.Id, true, default)).Error!.Kind);
        Assert.True((await service.SetStoreAsync(customer.Id, setup.Store.Id, false, default)).IsSuccess);
        Assert.True((await service.SetStoreAsync(customer.Id, setup.Store.Id, false, default)).IsSuccess);
        Assert.Empty((await service.StoresAsync(customer.Id, 1, 20, default)).Value.Items);
    }

    [Fact]
    public async Task HTTP_ignores_client_owner_and_hidden_or_purged_stores_become_private_tombstones()
    {
        await using var factory = new IdentityApiFactory(database);
        var setup = await ProductPublicationTestData.CreateAsync(database, factory);
        var customer = await MerchantTestAccounts.CreateAsync(factory, AccountType.Customer);
        var other = await MerchantTestAccounts.CreateAsync(factory, AccountType.Customer);
        using var client = factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(client, customer);
        var route = $"/api/v1/me/favorites/stores/{setup.Store.Id}?userId={other.Id}";
        using var save = await FavoriteTestRequests.SaveAsync(client, route);
        Assert.Equal(HttpStatusCode.NoContent, save.StatusCode);
        Assert.Equal(setup.Store.Name, Assert.Single((await client.GetFromJsonAsync<FavoritePage>("/api/v1/me/favorites/stores"))!.Items).Name);
        await using (var context = database.CreateContext())
        {
            var store = await context.Set<Store>().SingleAsync(value => value.Id == setup.Store.Id);
            Assert.True(store.TryModerate(StoreModerationAction.Hide, "private-admin-reason"));
            await context.SaveChangesAsync();
        }
        var page = (await client.GetFromJsonAsync<FavoritePage>("/api/v1/me/favorites/stores"))!;
        Assert.False(Assert.Single(page.Items).Available);
        Assert.Null(page.Items[0].Name);
        using var second = factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(second, other);
        Assert.Empty((await second.GetFromJsonAsync<FavoritePage>($"/api/v1/me/favorites/stores?userId={customer.Id}"))!.Items);
        await using (var context = database.CreateContext())
            await context.Set<Store>().Where(value => value.Id == setup.Store.Id).ExecuteDeleteAsync();
        Assert.Null(Assert.Single((await client.GetFromJsonAsync<FavoritePage>("/api/v1/me/favorites/stores"))!.Items).Name);
        using var removal = await client.DeleteBrowserAsync(route);
        Assert.Equal(HttpStatusCode.NoContent, removal.StatusCode);
    }

    [Fact]
    public async Task Pagination_is_bounded_and_pending_stores_and_unconfirmed_customers_cannot_save()
    {
        await using var factory = new IdentityApiFactory(database);
        var setup = await ProductPublicationTestData.CreateAsync(database, factory, approved: false);
        var customer = await MerchantTestAccounts.CreateAsync(factory, AccountType.Customer);
        var unconfirmed = await MerchantTestAccounts.CreateAsync(factory, AccountType.Customer, false);
        await using (var context = database.CreateContext())
        {
            context.AddRange(Enumerable.Range(0, 51).Select(_ => StoreFavorite.Create(customer.Id, Guid.NewGuid(), DateTimeOffset.UtcNow)));
            await context.SaveChangesAsync();
        }
        await using var scope = factory.Services.CreateAsyncScope();
        var service = scope.ServiceProvider.GetRequiredService<IFavoriteService>();
        var first = (await service.StoresAsync(customer.Id, 1, 50, default)).Value;
        var second = (await service.StoresAsync(customer.Id, 2, 50, default)).Value;
        Assert.Equal(50, first.Items.Length);
        Assert.True(first.HasMore);
        Assert.Single(second.Items);
        Assert.False(second.HasMore);
        Assert.Empty(first.Items.Select(value => value.TargetId).Intersect(second.Items.Select(value => value.TargetId)));
        Assert.Empty((await service.StoresAsync(customer.Id, 100000, 50, default)).Value.Items);
        Assert.Equal(ErrorKind.Validation, (await service.StoresAsync(customer.Id, 1, 51, default)).Error!.Kind);
        Assert.Equal(ErrorKind.NotFound, (await service.SetStoreAsync(customer.Id, setup.Store.Id, true, default)).Error!.Kind);
        Assert.Equal(ErrorKind.Forbidden, (await service.SetStoreAsync(unconfirmed.Id, setup.Store.Id, true, default)).Error!.Kind);
    }
}
