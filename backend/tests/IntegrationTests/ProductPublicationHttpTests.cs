using System.Net;
using System.Net.Http.Json;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Modules.Merchants;
using HawalekNow.Domain.Shared.Auditing;
using HawalekNow.Infrastructure.Modules.Identity;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.IntegrationTests;

public sealed class ProductPublicationHttpTests(SqlDatabase database) : IClassFixture<SqlDatabase>, IAsyncLifetime
{
    private readonly IdentityApiFactory factory = new(database);
    public Task InitializeAsync()
    {
        _ = factory.Services;
        return Task.CompletedTask;
    }

    public Task DisposeAsync() => factory.DisposeAsync().AsTask();
    private static async Task<HttpResponseMessage> PublishAsync(HttpClient client, Product product) => await client.PostBrowserJsonAsync($"/api/v1/merchants/products/{product.Id}/publish", new ProductVersionWrite(ProductPublicationTestData.Version(product)));
    [Fact]
    public async Task Approved_owner_publishes_directly_and_public_metadata_never_exposes_storage_keys_or_edit_versions()
    {
        var setup = await ProductPublicationTestData.CreateAsync(database, factory, images: 5, listings: 2);
        using var owner = factory.CreateHttpsClient();
        using var guest = factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(owner, setup.Owner);
        using (var response = await PublishAsync(owner, setup.Product))
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal("Published", (await response.Content.ReadFromJsonAsync<ProductDto>())!.Status);
        }

        using (var response = await guest.GetAsync($"/api/v1/products/{setup.Product.Id}"))
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.True(response.Headers.CacheControl?.NoStore);
            var product = (await response.Content.ReadFromJsonAsync<PublicProductDto>())!;
            Assert.Equal(5, product.Images.Length);
            Assert.Equal(2, product.Listings.Length);
            Assert.Single(product.Images, value => value.IsPrimary);
            var json = await response.Content.ReadAsStringAsync();
            Assert.DoesNotContain("rowVersion", json);
            Assert.DoesNotContain("displayKey", json);
            Assert.DoesNotContain("thumbnailKey", json);
            foreach (var image in setup.Product.Images)
            {
                Assert.DoesNotContain(image.DisplayKey, json);
                Assert.DoesNotContain(image.ThumbnailKey, json);
            }
        }

        await using var read = database.CreateContext();
        Assert.Single(await read.Set<AuditEntry>().Where(value => value.TargetId == setup.Product.Id && value.Operation == "Product.Publish").ToArrayAsync());
    }

    [Theory]
    [InlineData(false, 1, 1, HttpStatusCode.Forbidden)]
    [InlineData(true, 0, 1, HttpStatusCode.BadRequest)]
    [InlineData(true, 1, 0, HttpStatusCode.BadRequest)]
    public async Task Missing_approval_image_or_listing_cannot_publish(bool approved, int images, int listings, HttpStatusCode expected)
    {
        var setup = await ProductPublicationTestData.CreateAsync(database, factory, approved, images, listings);
        using var owner = factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(owner, setup.Owner);
        using var response = await PublishAsync(owner, setup.Product);
        Assert.Equal(expected, response.StatusCode);
        await using var read = database.CreateContext();
        Assert.Equal(ProductStatus.Draft, (await read.Set<Product>().SingleAsync(value => value.Id == setup.Product.Id)).Status);
        Assert.False(await read.Set<AuditEntry>().AnyAsync(value => value.TargetId == setup.Product.Id && value.Operation == "Product.Publish"));
    }

    [Theory]
    [InlineData("category-missing")]
    [InlineData("category-inactive")]
    [InlineData("category-wrong-activity")]
    [InlineData("primary-missing")]
    public async Task Invalid_category_or_missing_primary_cannot_publish_even_with_images_and_listing(string invalid)
    {
        var setup = await ProductPublicationTestData.CreateAsync(database, factory);
        await using (var context = database.CreateContext())
        {
            var product = await context.Set<Product>().SingleAsync(value => value.Id == setup.Product.Id);
            Assert.True(ProductText.TryCreate(product.Name, product.Details, product.Notes, out var text));
            if (invalid == "category-missing")
                product.Update(text!, null, DateTimeOffset.UtcNow);
            else if (invalid == "category-inactive")
                (await context.Set<Category>().SingleAsync(value => value.Id == setup.Category.Id)).SetActive(false);
            else if (invalid == "category-wrong-activity")
            {
                var activity = Activity.Create("آخر " + Guid.NewGuid(), "Other " + Guid.NewGuid());
                var category = Category.Create(activity.Id, null, "آخر", "Other");
                context.AddRange(activity, category);
                product.Update(text!, category.Id, DateTimeOffset.UtcNow);
            }
            else
                await context.Set<ProductImage>().Where(value => value.ProductId == product.Id).ExecuteUpdateAsync(set => set.SetProperty(value => value.IsPrimary, false));
            await context.SaveChangesAsync();
            setup = setup with
            {
                Product = product
            };
        }

        using var owner = factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(owner, setup.Owner);
        using var response = await PublishAsync(owner, setup.Product);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Unavailable_listing_and_closed_hours_remain_public_and_hidden_store_edits_do_not_bypass_visibility()
    {
        var setup = await ProductPublicationTestData.CreateAsync(database, factory);
        await using (var context = database.CreateContext())
        {
            var listing = await context.Set<ProductListing>().SingleAsync(value => value.ProductId == setup.Product.Id);
            listing.Update(0, ProductAvailability.Unavailable, DateTimeOffset.UtcNow);
            await context.SaveChangesAsync();
        }

        using var owner = factory.CreateHttpsClient();
        using var guest = factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(owner, setup.Owner);
        ProductDto product;
        using (var response = await PublishAsync(owner, setup.Product))
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            product = (await response.Content.ReadFromJsonAsync<ProductDto>())!;
        }

        using (var response = await guest.GetAsync($"/api/v1/products/{product.Id}"))
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal("Unavailable", Assert.Single((await response.Content.ReadFromJsonAsync<PublicProductDto>())!.Listings).Availability);
        }

        await using (var context = database.CreateContext())
        {
            Assert.True((await context.Set<Store>().SingleAsync(value => value.Id == setup.Store.Id)).TryModerate(StoreModerationAction.Hide, "hidden store"));
            await context.SaveChangesAsync();
        }

        using (var request = new HttpRequestMessage(HttpMethod.Put, $"/api/v1/merchants/products/{product.Id}")
        {
            Content = JsonContent.Create(new ProductUpdateWrite(product.RowVersion, "fix hidden content", "details", CategoryId: setup.Category.Id))
        }

        )
        {
            await BrowserRequests.AddCsrfAsync(owner, request);
            using var response = await owner.SendAsync(request);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        using var hidden = await guest.GetAsync($"/api/v1/products/{product.Id}");
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
    }

    [Theory]
    [InlineData("hide")]
    [InlineData("store-suspend")]
    [InlineData("merchant-suspend")]
    [InlineData("identity-delete")]
    [InlineData("unconfirmed")]
    [InlineData("category-inactive")]
    public async Task Public_product_rechecks_current_eligibility_after_publication(string action)
    {
        var setup = await ProductPublicationTestData.CreateAsync(database, factory);
        await using (var context = database.CreateContext())
            Assert.True((await ProductPublicationTestData.Service(context).PublishAsync(setup.Owner.Id, setup.Product.Id, ProductPublicationTestData.Version(setup.Product), default)).IsSuccess);
        using var guest = factory.CreateHttpsClient();
        using (var response = await guest.GetAsync($"/api/v1/products/{setup.Product.Id}"))
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        await using (var context = database.CreateContext())
        {
            if (action is "hide" or "store-suspend")
            {
                var store = await context.Set<Store>().SingleAsync(value => value.Id == setup.Store.Id);
                Assert.True(store.TryModerate(action == "hide" ? StoreModerationAction.Hide : StoreModerationAction.Suspend, "اختبار الأهلية"));
            }
            else if (action == "merchant-suspend")
                Assert.True((await context.Set<MerchantAccount>().SingleAsync(value => value.Id == setup.Owner.ProfileId)).TrySuspend());
            else if (action == "identity-delete")
                (await context.Set<ApplicationUser>().SingleAsync(value => value.Id == setup.Owner.Id)).MarkDeleted();
            else if (action == "unconfirmed")
                (await context.Set<ApplicationUser>().SingleAsync(value => value.Id == setup.Owner.Id)).EmailConfirmed = false;
            else
                (await context.Set<Category>().SingleAsync(value => value.Id == setup.Category.Id)).SetActive(false);
            await context.SaveChangesAsync();
        }

        using var hidden = await guest.GetAsync($"/api/v1/products/{setup.Product.Id}");
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
    }

    [Fact]
    public async Task Published_edits_and_listing_removal_preserve_minimum_content_and_versions()
    {
        var setup = await ProductPublicationTestData.CreateAsync(database, factory, listings: 2);
        using var owner = factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(owner, setup.Owner);
        ProductDto product;
        using (var response = await PublishAsync(owner, setup.Product))
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            product = (await response.Content.ReadFromJsonAsync<ProductDto>())!;
        }

        using (var request = new HttpRequestMessage(HttpMethod.Put, $"/api/v1/merchants/products/{product.Id}")
        {
            Content = JsonContent.Create(new ProductUpdateWrite(product.RowVersion, "invalid", "details"))
        }

        )
        {
            await BrowserRequests.AddCsrfAsync(owner, request);
            using var response = await owner.SendAsync(request);
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        using (var request = new HttpRequestMessage(HttpMethod.Put, $"/api/v1/merchants/products/{product.Id}")
        {
            Content = JsonContent.Create(new ProductUpdateWrite(product.RowVersion, "updated", "details", CategoryId: setup.Category.Id))
        }

        )
        {
            await BrowserRequests.AddCsrfAsync(owner, request);
            using var response = await owner.SendAsync(request);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            product = (await response.Content.ReadFromJsonAsync<ProductDto>())!;
            Assert.Equal("Published", product.Status);
        }

        var first = product.Listings[0];
        using (var response = await owner.DeleteBrowserAsync($"/api/v1/merchants/products/{product.Id}/listings/{first.BranchId}", new ProductListingRemoveWrite(product.RowVersion, first.RowVersion)))
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            product = (await response.Content.ReadFromJsonAsync<ProductDto>())!;
            Assert.Single(product.Listings);
        }

        var last = Assert.Single(product.Listings);
        using (var response = await owner.DeleteBrowserAsync($"/api/v1/merchants/products/{product.Id}/listings/{last.BranchId}", new ProductListingRemoveWrite(product.RowVersion, last.RowVersion)))
            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        using var guest = factory.CreateHttpsClient();
        using var publicRead = await guest.GetAsync($"/api/v1/products/{product.Id}");
        Assert.Equal(HttpStatusCode.OK, publicRead.StatusCode);
    }
}
