using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Modules.Identity;
using HawalekNow.Domain.Modules.Merchants;
using HawalekNow.Domain.Shared.Auditing;
using HawalekNow.Infrastructure.Modules.Identity;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.IntegrationTests;

public sealed class ProductImageHttpTests(SqlDatabase database) : IClassFixture<SqlDatabase>, IAsyncLifetime
{
    private readonly string root = StoreTestData.Root();
    private IdentityApiFactory factory = null!;
    public Task InitializeAsync()
    {
        factory = new(database, settings: new Dictionary<string, string?> { ["FileStorage:Root"] = root });
        _ = factory.Services;
        return Task.CompletedTask;
    }

    public Task DisposeAsync() => factory.DisposeAsync().AsTask();
    private static string Route(Guid id) => $"/api/v1/merchants/products/{id}/images";
    private static async Task<HttpResponseMessage> UploadAsync(HttpClient client, Guid id, string version, byte[]? bytes = null, bool csrf = true, string? origin = null)
    {
        using var content = new MultipartFormDataContent();
        content.Add(new StringContent(version), "rowVersion");
        var file = new ByteArrayContent(bytes ?? StorageTestImages.Png(2000, 1000));
        file.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
        content.Add(file, "file", "../../untrusted-name.svg");
        using var request = new HttpRequestMessage(HttpMethod.Post, Route(id))
        {
            Content = content
        };
        if (origin is not null)
            request.Headers.Add("Origin", origin);
        if (csrf)
            await BrowserRequests.AddCsrfAsync(client, request);
        return await client.SendAsync(request);
    }

    private static async Task<ProductDto> ProductAsync(HttpResponseMessage response)
    {
        using (response)
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            return (await response.Content.ReadFromJsonAsync<ProductDto>())!;
        }
    }

    private static async Task<HttpResponseMessage> PrimaryAsync(HttpClient client, ProductDto product, Guid imageId)
    {
        using var request = new HttpRequestMessage(HttpMethod.Put, Route(product.Id) + $"/{imageId}/primary")
        {
            Content = JsonContent.Create(new ProductVersionWrite(product.RowVersion))
        };
        await BrowserRequests.AddCsrfAsync(client, request);
        return await client.SendAsync(request);
    }

    [Theory]
    [InlineData("version")]
    [InlineData("empty")]
    [InlineData("too-large")]
    public async Task Multipart_file_limits_and_invalid_versions_reject_without_metadata_or_audit(string invalid)
    {
        var setup = await ProductPublicationTestData.CreateAsync(database, factory, images: 0);
        using var owner = factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(owner, setup.Owner);
        var bytes = invalid == "too-large" ? new byte[HawalekNow.Application.Shared.Storage.ImageStorageLimits.ProductMaxInputBytes + 1] : invalid == "empty" ? [] : StorageTestImages.Png();
        using var response = await UploadAsync(owner, setup.Product.Id, invalid == "version" ? "invalid" : ProductPublicationTestData.Version(setup.Product), bytes);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        await using var read = database.CreateContext();
        Assert.False(await read.Set<ProductImage>().AnyAsync(value => value.ProductId == setup.Product.Id));
        Assert.False(await read.Set<AuditEntry>().AnyAsync(value => value.TargetId == setup.Product.Id && value.Operation == "Product.Image.Add"));
    }

    [Fact]
    public async Task Real_product_HTTP_accepts_content_larger_than_logo_limit_and_returns_two_variants()
    {
        var setup = await ProductPublicationTestData.CreateAsync(database, factory, images: 0);
        using var owner = factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(owner, setup.Owner);
        var bytes = StorageTestImages.Png(1024, 1024, noise: true);
        Assert.True(bytes.Length > HawalekNow.Application.Shared.Storage.ImageStorageLimits.MaxInputBytes);
        var product = await ProductAsync(await UploadAsync(owner, setup.Product.Id, ProductPublicationTestData.Version(setup.Product), bytes));
        var image = Assert.Single(product.Images);
        Assert.Equal(1024, image.Width);
        Assert.Equal(1024, image.Height);
        using var thumbnail = await owner.GetAsync(Route(product.Id) + $"/{image.Id}/thumbnail");
        Assert.Equal(HttpStatusCode.OK, thumbnail.StatusCode);
        using var decoded = new ImageMagick.MagickImage(await thumbnail.Content.ReadAsByteArrayAsync());
        Assert.Equal(320u, decoded.Width);
        Assert.Equal(320u, decoded.Height);
    }

    [Fact]
    public async Task Real_HTTP_journey_creates_product_lists_two_branches_uploads_five_images_publishes_reads_edits_and_removes_primary_safely()
    {
        var setup = await ProductPublicationTestData.CreateAsync(database, factory, images: 0, listings: 2);
        using var owner = factory.CreateHttpsClient();
        using var guest = factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(owner, setup.Owner);
        var product = await ProductAsync(await owner.PostBrowserJsonAsync($"/api/v1/merchants/stores/{setup.Store.Id}/products", new ProductCreateWrite("قميص", "مقاس M لون أزرق", "قطن", setup.Category.Id)));
        foreach (var pair in setup.Branches.Select((branch, index) => (branch, index)))
        {
            using var request = new HttpRequestMessage(HttpMethod.Put, $"/api/v1/merchants/products/{product.Id}/listings/{pair.branch.Id}")
            {
                Content = JsonContent.Create(new ProductListingWrite(product.RowVersion, 80 + pair.index * 40, pair.index == 0 ? "Available" : "Limited"))
            };
            await BrowserRequests.AddCsrfAsync(owner, request);
            product = await ProductAsync(await owner.SendAsync(request));
        }

        Assert.Equal(new[] { 80m, 120m }, product.Listings.Select(value => value.Price).Order().ToArray());
        var initialVersion = product.RowVersion;
        for (var index = 0; index < 5; index++)
            product = await ProductAsync(await UploadAsync(owner, product.Id, product.RowVersion));
        Assert.Equal(5, product.Images.Length);
        Assert.Single(product.Images, value => value.IsPrimary);
        using (var denied = await guest.GetAsync($"/api/v1/products/{product.Id}/images/{product.Images[0].Id}/display"))
            Assert.Equal(HttpStatusCode.NotFound, denied.StatusCode);
        using (var stale = await UploadAsync(owner, product.Id, initialVersion))
            Assert.Equal(HttpStatusCode.Conflict, stale.StatusCode);
        using (var sixth = await UploadAsync(owner, product.Id, product.RowVersion))
            Assert.Equal(HttpStatusCode.Conflict, sixth.StatusCode);
        product = await ProductAsync(await PrimaryAsync(owner, product, product.Images[3].Id));
        Assert.True(product.Images[3].IsPrimary);
        product = await ProductAsync(await owner.PostBrowserJsonAsync($"/api/v1/merchants/products/{product.Id}/publish", new ProductVersionWrite(product.RowVersion)));
        Assert.Equal("Published", product.Status);
        foreach (var (variant, width, height) in new[]
        {
            ("display", 1600u, 800u),
            ("thumbnail", 320u, 160u)
        }

        )
        {
            using var response = await guest.GetAsync($"/api/v1/products/{product.Id}/images/{product.Images[0].Id}/{variant}");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal("image/png", response.Content.Headers.ContentType?.MediaType);
            Assert.True(response.Headers.CacheControl?.NoStore);
            Assert.Equal("nosniff", Assert.Single(response.Headers.GetValues("X-Content-Type-Options")));
            using var image = new ImageMagick.MagickImage(await response.Content.ReadAsByteArrayAsync());
            Assert.Equal(width, image.Width);
            Assert.Equal(height, image.Height);
        }

        using (var request = new HttpRequestMessage(HttpMethod.Put, $"/api/v1/merchants/products/{product.Id}")
        {
            Content = JsonContent.Create(new ProductUpdateWrite(product.RowVersion, "قميص معدل", "مقاس L", CategoryId: setup.Category.Id))
        }

        )
        {
            await BrowserRequests.AddCsrfAsync(owner, request);
            product = await ProductAsync(await owner.SendAsync(request));
            Assert.Equal("Published", product.Status);
        }

        var removed = product.Images.Single(value => value.IsPrimary).Id;
        product = await ProductAsync(await owner.DeleteBrowserAsync(Route(product.Id) + $"/{removed}", new ProductVersionWrite(product.RowVersion)));
        Assert.Equal(4, product.Images.Length);
        Assert.Single(product.Images, value => value.IsPrimary);
        using (var missing = await guest.GetAsync($"/api/v1/products/{product.Id}/images/{removed}/display"))
            Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        using var published = await guest.GetAsync($"/api/v1/products/{product.Id}");
        Assert.Equal(HttpStatusCode.OK, published.StatusCode);
        var json = await published.Content.ReadAsStringAsync();
        Assert.DoesNotContain("rowVersion", json);
        Assert.DoesNotContain("displayKey", json);
        await using var read = database.CreateContext();
        Assert.Equal(4, await read.Set<ProductImage>().CountAsync(value => value.ProductId == product.Id));
        Assert.Equal(5, await read.Set<AuditEntry>().CountAsync(value => value.TargetId == product.Id && value.Operation == "Product.Image.Add"));
        foreach (var image in await read.Set<ProductImage>().Where(value => value.ProductId == product.Id).ToArrayAsync())
        {
            Assert.DoesNotContain(image.DisplayKey, json);
            Assert.DoesNotContain(image.ThumbnailKey, json);
        }
    }

    [Fact]
    public async Task Pending_owner_prepares_and_reads_private_images_but_no_public_route_or_publish_is_available()
    {
        var setup = await ProductPublicationTestData.CreateAsync(database, factory, approved: false, images: 0);
        using var owner = factory.CreateHttpsClient();
        using var guest = factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(owner, setup.Owner);
        var product = await ProductAsync(await UploadAsync(owner, setup.Product.Id, ProductPublicationTestData.Version(setup.Product)));
        var image = Assert.Single(product.Images);
        using (var read = await owner.GetAsync(Route(product.Id) + $"/{image.Id}/thumbnail"))
            Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        using (var read = await guest.GetAsync($"/api/v1/products/{product.Id}/images/{image.Id}/display"))
            Assert.Equal(HttpStatusCode.NotFound, read.StatusCode);
        using var publish = await owner.PostBrowserJsonAsync($"/api/v1/merchants/products/{product.Id}/publish", new ProductVersionWrite(product.RowVersion));
        Assert.Equal(HttpStatusCode.Forbidden, publish.StatusCode);
    }

    [Fact]
    public async Task Upload_requires_cookie_CSRF_live_ownership_and_real_content_without_partial_metadata_or_audit()
    {
        var setup = await ProductPublicationTestData.CreateAsync(database, factory, images: 0);
        var other = await MerchantTestAccounts.CreateAsync(factory, AccountType.Merchant);
        using var owner = factory.CreateHttpsClient();
        using var stranger = factory.CreateHttpsClient();
        using var guest = factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(owner, setup.Owner);
        await MerchantTestAccounts.LoginAsync(stranger, other);
        var version = ProductPublicationTestData.Version(setup.Product);
        using (var response = await UploadAsync(guest, setup.Product.Id, version))
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        using (var response = await UploadAsync(owner, setup.Product.Id, version, csrf: false))
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        using (var response = await UploadAsync(owner, setup.Product.Id, version, csrf: false, origin: "https://foreign.invalid"))
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        using (var response = await UploadAsync(stranger, setup.Product.Id, version))
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        using (var response = await UploadAsync(owner, setup.Product.Id, version, "<svg><script>active</script></svg>"u8.ToArray()))
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        await using var read = database.CreateContext();
        Assert.False(await read.Set<ProductImage>().AnyAsync(value => value.ProductId == setup.Product.Id));
        Assert.False(await read.Set<AuditEntry>().AnyAsync(value => value.TargetId == setup.Product.Id && value.Operation == "Product.Image.Add"));
        var product = await ProductAsync(await UploadAsync(owner, setup.Product.Id, version, StorageTestImages.Png()));
        var image = Assert.Single(product.Images);
        using (var response = await stranger.GetAsync(Route(product.Id) + $"/{image.Id}/display"))
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        using (var response = await owner.GetAsync(Route(product.Id) + $"/{image.Id}/arbitrary-key"))
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData("hide")]
    [InlineData("store-suspend")]
    [InlineData("merchant-suspend")]
    [InlineData("identity-delete")]
    [InlineData("unconfirmed")]
    [InlineData("category-inactive")]
    public async Task Direct_public_image_URL_rechecks_current_account_store_and_catalog_eligibility(string action)
    {
        var setup = await ProductPublicationTestData.CreateAsync(database, factory, images: 0);
        using var owner = factory.CreateHttpsClient();
        using var guest = factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(owner, setup.Owner);
        var product = await ProductAsync(await UploadAsync(owner, setup.Product.Id, ProductPublicationTestData.Version(setup.Product), StorageTestImages.Png()));
        product = await ProductAsync(await owner.PostBrowserJsonAsync($"/api/v1/merchants/products/{product.Id}/publish", new ProductVersionWrite(product.RowVersion)));
        var url = $"/api/v1/products/{product.Id}/images/{product.Images[0].Id}/display";
        using (var response = await guest.GetAsync(url))
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        await using (var context = database.CreateContext())
        {
            if (action is "hide" or "store-suspend")
                Assert.True((await context.Set<Store>().SingleAsync(value => value.Id == setup.Store.Id)).TryModerate(action == "hide" ? StoreModerationAction.Hide : StoreModerationAction.Suspend, "eligibility test"));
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

        using var hidden = await guest.GetAsync(url);
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
    }

    [Fact]
    public async Task Published_last_image_cannot_be_removed_and_primary_switch_changes_version_even_at_same_time()
    {
        var setup = await ProductPublicationTestData.CreateAsync(database, factory, images: 0);
        using var owner = factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(owner, setup.Owner);
        var product = await ProductAsync(await UploadAsync(owner, setup.Product.Id, ProductPublicationTestData.Version(setup.Product), StorageTestImages.Png()));
        product = await ProductAsync(await owner.PostBrowserJsonAsync($"/api/v1/merchants/products/{product.Id}/publish", new ProductVersionWrite(product.RowVersion)));
        var image = Assert.Single(product.Images);
        var version = product.RowVersion;
        using (var response = await owner.DeleteBrowserAsync(Route(product.Id) + $"/{image.Id}", new ProductVersionWrite(version)))
            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        product = await ProductAsync(await PrimaryAsync(owner, product, image.Id));
        Assert.NotEqual(version, product.RowVersion);
        using var stale = await owner.DeleteBrowserAsync(Route(product.Id) + $"/{image.Id}", new ProductVersionWrite(version));
        Assert.Equal(HttpStatusCode.Conflict, stale.StatusCode);
    }
}
