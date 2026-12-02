using System.Data.SqlTypes;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Modules.Identity;
using HawalekNow.Domain.Modules.Merchants;
using HawalekNow.Infrastructure.Modules.Identity;
using HawalekNow.Infrastructure.Shared.Storage;
using HawalekNow.IntegrationTests.Fixtures.ProductList;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.IntegrationTests;

public sealed class ProductListHttpTests(SqlDatabase database) : IClassFixture<SqlDatabase>, IAsyncLifetime
{
    private IdentityApiFactory factory = null!;

    public Task InitializeAsync()
    {
        factory = new(database, settings: new Dictionary<string, string?> { ["FileStorage:Root"] = StoreTestData.Root() });
        _ = factory.Services;
        return Task.CompletedTask;
    }

    public Task DisposeAsync() => factory.DisposeAsync().AsTask();

    [Fact]
    public async Task Owner_lists_draft_published_and_hidden_products_without_trash_other_stores_or_private_fields()
    {
        var setup = await ProductPublicationTestData.CreateAsync(database, factory);
        var other = await ProductPublicationTestData.CreateAsync(database, factory);
        var drafts = await ProductListTestData.DraftsAsync(database, setup.Store.Id, 2, setup.Product.CreatedAt.AddSeconds(1));
        await using (var context = database.CreateContext())
        {
            Assert.True((await ProductPublicationTestData.Service(context).PublishAsync(setup.Owner.Id, setup.Product.Id,
                ProductPublicationTestData.Version(setup.Product), default)).IsSuccess);
            Assert.True((await context.Set<Product>().SingleAsync(value => value.Id == drafts[0].Id)).SetHidden(true, "مراجعة", TimeProvider.System.GetUtcNow()));
            Assert.True((await context.Set<Product>().SingleAsync(value => value.Id == drafts[1].Id)).RequestDelete(setup.Owner.Id, TimeProvider.System.GetUtcNow()));
            await context.SaveChangesAsync();
        }

        using var client = factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(client, setup.Owner);
        using var response = await client.GetAsync($"/api/v1/merchants/stores/{setup.Store.Id}/products");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(response.Headers.CacheControl?.NoStore);
        var page = (await response.Content.ReadFromJsonAsync<CatalogPage<ProductListItemDto>>())!;
        Assert.Equal(1, page.Page);
        Assert.Equal(20, page.PageSize);
        Assert.False(page.HasMore);
        Assert.Equal(2, page.Items.Length);
        var published = Assert.Single(page.Items, value => value.Status == "Published");
        Assert.Equal(setup.Product.Id, published.Id);
        Assert.Equal(setup.Product.Name, published.Name);
        Assert.Equal(setup.Category.Id, published.CategoryId);
        Assert.NotEmpty(published.RowVersion);
        Assert.Equal(setup.Product.Images.Single().Id, published.PrimaryImage!.Id);
        Assert.Equal(2, published.PrimaryImage.Width);
        var draft = Assert.Single(page.Items, value => value.Status == "Draft");
        Assert.True(draft.IsHidden);
        Assert.Equal("مراجعة", draft.HiddenReason);
        Assert.Null(draft.PrimaryImage);
        Assert.All(page.Items, value => Assert.Equal(setup.Store.Id, value.StoreId));
        Assert.DoesNotContain(page.Items, value => value.Id == other.Product.Id || value.Id == drafts[1].Id);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var properties = json.RootElement.GetProperty("items")[0].EnumerateObject().Select(value => value.Name).Order().ToArray();
        Assert.Equal(new[] { "categoryId", "createdAt", "hiddenReason", "id", "isHidden", "lastUpdatedAt", "name", "primaryImage", "rowVersion", "status", "storeId" }.Order(), properties);
        var raw = json.RootElement.GetRawText();
        foreach (var field in new[] { "displayKey", "thumbnailKey", "deletionGeneration", "scheduledPurgeJobId", "deletedBy", "actorId", "merchantAccountId" })
            Assert.DoesNotContain(field, raw);
        using var guest = factory.CreateHttpsClient();
        using var hiddenPublic = await guest.GetAsync($"/api/v1/products/{draft.Id}");
        Assert.Equal(HttpStatusCode.NotFound, hiddenPublic.StatusCode);
    }

    [Fact]
    public async Task Pagination_is_bounded_stable_for_timestamp_ties_and_returns_empty_pages()
    {
        var setup = await ProductPublicationTestData.CreateAsync(database, factory, images: 0);
        var drafts = await ProductListTestData.DraftsAsync(database, setup.Store.Id, 51, setup.Product.CreatedAt.AddSeconds(1));
        var expected = new[] { setup.Product.Id }.Concat(drafts.OrderBy(value => new SqlGuid(value.Id)).Select(value => value.Id)).ToArray();
        using var client = factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(client, setup.Owner);
        var route = $"/api/v1/merchants/stores/{setup.Store.Id}/products";
        var first = (await client.GetFromJsonAsync<CatalogPage<ProductListItemDto>>(route + "?pageSize=50"))!;
        var repeated = (await client.GetFromJsonAsync<CatalogPage<ProductListItemDto>>(route + "?pageSize=50"))!;
        var second = (await client.GetFromJsonAsync<CatalogPage<ProductListItemDto>>(route + "?page=2&pageSize=50"))!;
        var empty = (await client.GetFromJsonAsync<CatalogPage<ProductListItemDto>>(route + "?page=100000&pageSize=50"))!;
        Assert.Equal(expected.Take(50), first.Items.Select(value => value.Id));
        Assert.Equal(first.Items.Select(value => value.Id), repeated.Items.Select(value => value.Id));
        Assert.True(first.HasMore);
        Assert.Equal(expected.Skip(50), second.Items.Select(value => value.Id));
        Assert.False(second.HasMore);
        Assert.Equal(2, second.Page);
        Assert.Equal(50, second.PageSize);
        Assert.Empty(empty.Items);
        Assert.False(empty.HasMore);
        Assert.Equal(100000, empty.Page);
        var defaults = (await client.GetFromJsonAsync<CatalogPage<ProductListItemDto>>(route))!;
        Assert.Equal(expected.Take(20), defaults.Items.Select(value => value.Id));
        Assert.True(defaults.HasMore);
        Assert.Equal(20, defaults.PageSize);
    }

    [Fact]
    public async Task Store_with_no_products_returns_successful_empty_page()
    {
        var owner = await MerchantTestAccounts.CreateAsync(factory, AccountType.Merchant);
        var store = await StoreTestData.CreateAsync(database, owner, new LocalFileStorage(StoreTestData.Root(), TimeProvider.System));
        using var client = factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(client, owner);
        var page = (await client.GetFromJsonAsync<CatalogPage<ProductListItemDto>>($"/api/v1/merchants/stores/{store.Id}/products"))!;
        Assert.Empty(page.Items);
        Assert.False(page.HasMore);
        Assert.Equal(1, page.Page);
    }

    [Fact]
    public async Task Foreign_and_missing_stores_are_not_found_in_HTTP_and_direct_data_access()
    {
        var setup = await ProductPublicationTestData.CreateAsync(database, factory, approved: false, images: 0);
        var other = await MerchantTestAccounts.CreateAsync(factory, AccountType.Merchant);
        var customer = await MerchantTestAccounts.CreateAsync(factory, AccountType.Customer);
        using var client = factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(client, other);
        foreach (var storeId in new[] { setup.Store.Id, Guid.NewGuid() })
        {
            using var response = await client.GetAsync($"/api/v1/merchants/stores/{storeId}/products?actorId={setup.Owner.Id}");
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            Assert.Equal("application/problem+json", response.Content.Headers.ContentType!.MediaType);
            await using var context = database.CreateContext();
            var result = await ProductPublicationTestData.Service(context).ListAsync(other.Id, storeId, 1, 20, default);
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorKind.NotFound, result.Error!.Kind);
        }
        await using var read = database.CreateContext();
        Assert.Equal(ErrorKind.Forbidden, (await ProductPublicationTestData.Service(read).ListAsync(customer.Id, setup.Store.Id, 1, 20, default)).Error!.Kind);
    }

    [Theory]
    [InlineData("guest", 401)]
    [InlineData("customer", 403)]
    [InlineData("admin", 403)]
    public async Task Merchant_policy_rejects_other_principals(string actor, int status)
    {
        var setup = await ProductPublicationTestData.CreateAsync(database, factory, images: 0);
        using var client = factory.CreateHttpsClient();
        if (actor != "guest")
            await MerchantTestAccounts.LoginAsync(client, await MerchantTestAccounts.CreateAsync(factory, actor == "admin" ? AccountType.Admin : AccountType.Customer));
        using var response = await client.GetAsync($"/api/v1/merchants/stores/{setup.Store.Id}/products");
        Assert.Equal(status, (int)response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType!.MediaType);
        Assert.Null(response.Headers.Location);
    }

    [Theory]
    [InlineData("Pending", 200)]
    [InlineData("ChangesRequested", 200)]
    [InlineData("Approved", 200)]
    [InlineData("Rejected", 403)]
    [InlineData("Suspended", 401)]
    [InlineData("store-hidden", 200)]
    [InlineData("store-suspended", 200)]
    [InlineData("unconfirmed", 403)]
    [InlineData("deleted", 401)]
    public async Task Reads_recheck_current_merchant_eligibility_without_requiring_public_store_access(string state, int status)
    {
        var setup = await ProductPublicationTestData.CreateAsync(database, factory, approved: false, images: 0);
        using var client = factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(client, setup.Owner);
        await using (var context = database.CreateContext())
        {
            var account = await context.Set<MerchantAccount>().SingleAsync(value => value.Id == setup.Owner.ProfileId);
            if (state is "ChangesRequested" or "Approved" or "Rejected")
                Assert.True(account.TryReview(Enum.Parse<MerchantApprovalStatus>(state)));
            else if (state == "Suspended")
            {
                Assert.True(account.TryReview(MerchantApprovalStatus.Approved));
                Assert.True(account.TrySuspend());
            }
            else if (state.StartsWith("store-", StringComparison.Ordinal))
                Assert.True((await context.Set<Store>().SingleAsync(value => value.Id == setup.Store.Id)).TryModerate(
                    state == "store-hidden" ? StoreModerationAction.Hide : StoreModerationAction.Suspend, "اختبار قراءة المالك"));
            else if (state == "unconfirmed")
                (await context.Set<ApplicationUser>().SingleAsync(value => value.Id == setup.Owner.Id)).EmailConfirmed = false;
            else if (state == "deleted")
                (await context.Set<ApplicationUser>().SingleAsync(value => value.Id == setup.Owner.Id)).MarkDeleted();
            await context.SaveChangesAsync();
        }

        using var response = await client.GetAsync($"/api/v1/merchants/stores/{setup.Store.Id}/products");
        Assert.Equal(status, (int)response.StatusCode);
        await using var read = database.CreateContext();
        var result = await ProductPublicationTestData.Service(read).ListAsync(setup.Owner.Id, setup.Store.Id, 1, 20, default);
        Assert.Equal(status == 200, result.IsSuccess);
        if (result.IsSuccess)
            Assert.Equal(setup.Product.Id, Assert.Single(result.Value.Items).Id);
        else
            Assert.Equal(ErrorKind.Forbidden, result.Error!.Kind);
    }

    [Theory]
    [InlineData("page=0")]
    [InlineData("page=-1")]
    [InlineData("page=100001")]
    [InlineData("pageSize=0")]
    [InlineData("pageSize=51")]
    [InlineData("page=invalid")]
    [InlineData("pageSize=2147483648")]
    public async Task Invalid_pagination_returns_validation_problem(string query)
    {
        var setup = await ProductPublicationTestData.CreateAsync(database, factory, images: 0);
        using var client = factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(client, setup.Owner);
        using var response = await client.GetAsync($"/api/v1/merchants/stores/{setup.Store.Id}/products?{query}");
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType!.MediaType);
        using var problem = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(400, problem.RootElement.GetProperty("status").GetInt32());
        Assert.Equal(response.Headers.GetValues("X-Correlation-ID").Single(), problem.RootElement.GetProperty("correlationId").GetString());
    }

    [Theory]
    [InlineData(0, 20)]
    [InlineData(100001, 20)]
    [InlineData(1, 0)]
    [InlineData(1, 51)]
    public async Task Direct_data_access_validates_pagination_before_querying(int page, int pageSize)
    {
        await using var context = database.CreateContext();
        var result = await ProductPublicationTestData.Service(context).ListAsync(Guid.NewGuid(), Guid.NewGuid(), page, pageSize, default);
        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorKind.Validation, result.Error!.Kind);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Direct_data_access_requires_actor_and_store(bool emptyActor)
    {
        await using var context = database.CreateContext();
        var result = await ProductPublicationTestData.Service(context).ListAsync(
            emptyActor ? Guid.Empty : Guid.NewGuid(), emptyActor ? Guid.NewGuid() : Guid.Empty, 1, 20, default);
        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorKind.Validation, result.Error!.Kind);
    }
}
