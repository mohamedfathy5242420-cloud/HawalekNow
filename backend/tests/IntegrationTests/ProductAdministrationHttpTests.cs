using System.Net;
using System.Net.Http.Json;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Modules.Merchants;
using HawalekNow.Domain.Shared.Auditing;
using HawalekNow.Infrastructure.Modules.Identity;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.IntegrationTests;

public sealed class ProductAdministrationHttpTests : ProductAdministrationFixture
{
    [Fact]
    public async Task Admin_creates_real_product_on_behalf_edits_branch_prices_photos_and_content_and_preserves_audited_moderation_through_Trash()
    {
        var setup = await SetupAsync();
        using var admin = Factory.CreateHttpsClient();
        using var owner = Factory.CreateHttpsClient();
        using var guest = Factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(admin, setup.Seed.Admin);
        await MerchantTestAccounts.LoginAsync(owner, setup.Seed.Owner);
        ProductDto product;
        using (var response = await admin.PostBrowserJsonAsync($"/api/v1/admin/stores/{setup.Seed.Store.Id}/products", new AdminProductCreateWrite(new("إضافة الإدارة", "تفاصيل", "notes", setup.Seed.Category.Id), "  created on behalf  ")))
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            product = (await response.Content.ReadFromJsonAsync<ProductDto>())!;
        }

        Assert.Equal("Draft", product.Status);
        var route = $"/api/v1/admin/products/{product.Id}";
        product = await PutAsync(admin, route + $"/listings/{setup.Seed.Branches[0].Id}", new AdminProductListingWrite(new(product.RowVersion, 25.50m, "Limited"), "branch setup"));
        for (var index = 0; index < 2; index++)
        {
            using var form = new MultipartFormDataContent();
            form.Add(new StringContent(product.RowVersion), "rowVersion");
            form.Add(new StringContent("photo correction"), "reason");
            form.Add(new ByteArrayContent(StorageTestImages.Png(4 + index, 2)), "file", "untrusted.exe");
            using var request = new HttpRequestMessage(HttpMethod.Post, route + "/images")
            {
                Content = form
            };
            await BrowserRequests.AddCsrfAsync(admin, request);
            using var response = await admin.SendAsync(request);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            product = (await response.Content.ReadFromJsonAsync<ProductDto>())!;
        }

        product = await PutAsync(admin, route + $"/images/{product.Images[1].Id}/primary", new AdminProductVersionWrite(product.RowVersion, "select best photo"));
        Assert.True(product.Images[1].IsPrimary);
        product = await PostAsync(admin, route + "/publish", new AdminProductVersionWrite(product.RowVersion, "publication checked"));
        using (var response = await guest.GetAsync($"/api/v1/products/{product.Id}"))
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var staleVersion = product.RowVersion;
        product = await PutAsync(admin, route, new AdminProductUpdateWrite(new(product.RowVersion, "تصحيح", "a", null, product.CategoryId), "correct details"));
        using (var request = new HttpRequestMessage(HttpMethod.Put, route)
        {
            Content = JsonContent.Create(new AdminProductUpdateWrite(new(staleVersion, "stale", "a", null, product.CategoryId), "old version"))
        }

        )
        {
            await BrowserRequests.AddCsrfAsync(admin, request);
            using var response = await admin.SendAsync(request);
            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        }

        product = await PutAsync(admin, route + $"/listings/{setup.Seed.Branches[0].Id}", new AdminProductListingWrite(new(product.RowVersion, 0, "Unavailable", product.Listings[0].RowVersion), "price correction"));
        Assert.Equal("Published", product.Status);
        Assert.Equal(0, product.Listings[0].Price);
        using (var response = await admin.DeleteBrowserAsync(route + $"/images/{product.Images[0].Id}", new AdminProductVersionWrite(product.RowVersion, "remove obsolete photo")))
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            product = (await response.Content.ReadFromJsonAsync<ProductDto>())!;
        }

        using (var response = await admin.DeleteBrowserAsync(route + $"/images/{product.Images[0].Id}", new AdminProductVersionWrite(product.RowVersion, "cannot remove last")))
            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        using (var response = await admin.DeleteBrowserAsync(route + $"/listings/{setup.Seed.Branches[0].Id}", new AdminProductListingRemoveWrite(new(product.RowVersion, product.Listings[0].RowVersion), "cannot remove last")))
            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        product = await PostAsync(admin, route + "/hide", new AdminProductVersionWrite(product.RowVersion, "  unsuitable content  "));
        Assert.True(product.IsHidden);
        Assert.Equal("unsuitable content", product.HiddenReason);
        Assert.Equal("Published", product.Status);
        using (var response = await owner.PostBrowserJsonAsync($"/api/v1/merchants/products/{product.Id}/publish", new ProductVersionWrite(product.RowVersion)))
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        product = await PutAsync(owner, $"/api/v1/merchants/products/{product.Id}", new ProductUpdateWrite(product.RowVersion, "merchant repair", "details", CategoryId: product.CategoryId));
        Assert.True(product.IsHidden);
        using (var response = await admin.DeleteBrowserAsync(route, new AdminProductVersionWrite(product.RowVersion, "move to trash")))
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            product = (await response.Content.ReadFromJsonAsync<ProductDto>())!;
        }

        Assert.Equal(Clock.GetUtcNow().AddDays(30), product.PurgeAt);
        using (var response = await admin.GetAsync($"/api/v1/admin/stores/{product.StoreId}/products?trash=true&pageSize=1"))
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(product.Id, Assert.Single((await response.Content.ReadFromJsonAsync<CatalogPage<ProductDto>>())!.Items).Id);
        }

        product = await PostAsync(admin, route + "/restore", new AdminProductVersionWrite(product.RowVersion, "restore reviewed content"));
        Assert.Null(product.DeletedAt);
        Assert.True(product.IsHidden);
        foreach (var variant in new[]
        {
            "display",
            "thumbnail"
        }

        )
        {
            using (var response = await guest.GetAsync($"/api/v1/products/{product.Id}/images/{product.Images[0].Id}/{variant}"))
                Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            using (var response = await admin.GetAsync(route + $"/images/{product.Images[0].Id}/{variant}"))
            {
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
                Assert.Equal("nosniff", Assert.Single(response.Headers.GetValues("X-Content-Type-Options")));
                Assert.True(response.Headers.CacheControl?.NoStore);
            }
        }

        product = await PostAsync(admin, route + "/publish", new AdminProductVersionWrite(product.RowVersion, "restored publication checked"));
        Assert.False(product.IsHidden);
        Assert.Null(product.HiddenReason);
        using (var response = await guest.GetAsync($"/api/v1/products/{product.Id}/images/{product.Images[0].Id}/display"))
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using (var response = await admin.GetAsync(route + "/audit?pageSize=50"))
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var rows = (await response.Content.ReadFromJsonAsync<CatalogPage<ProductAuditDto>>())!.Items;
            Assert.Contains(rows, value => value.Operation == "Product.Admin.CreateDraft" && value.Reason == "created on behalf");
            Assert.Contains(rows, value => value.Operation == "Product.Admin.Hide" && value.Reason == "unsuitable content");
            Assert.Contains(rows, value => value.Operation == "Product.Admin.Delete");
            Assert.Contains(rows, value => value.Operation == "Product.Admin.Restore");
            Assert.All(rows.Where(value => value.Operation.StartsWith("Product.Admin.", StringComparison.Ordinal)), value =>
            {
                Assert.Equal(setup.Seed.Admin.Id, value.ActorId);
                Assert.False(string.IsNullOrWhiteSpace(value.Reason));
            });
        }

        using (var response = await owner.GetAsync(route + "/audit"))
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Admin_cookie_CSRF_validation_reasons_and_page_bounds_are_required_without_mutation()
    {
        var setup = await SetupAsync();
        using var admin = Factory.CreateHttpsClient();
        using var owner = Factory.CreateHttpsClient();
        using var guest = Factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(admin, setup.Seed.Admin);
        await MerchantTestAccounts.LoginAsync(owner, setup.Seed.Owner);
        var route = $"/api/v1/admin/products/{setup.Product.Id}";
        var value = new AdminProductVersionWrite(setup.Product.RowVersion, "reason");
        using (var response = await guest.PostBrowserJsonAsync(route + "/hide", value))
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        using (var response = await owner.PostBrowserJsonAsync(route + "/hide", value))
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        using (var response = await admin.PostAsJsonAsync(route + "/hide", value))
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        foreach (var reason in new[]
        {
            "",
            "  ",
            new string ('x', 1001),
            "bad\0reason"
        }

        )
        {
            using var response = await admin.PostBrowserJsonAsync(route + "/hide", new AdminProductVersionWrite(setup.Product.RowVersion, reason));
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        using (var response = await admin.GetAsync($"/api/v1/admin/stores/{setup.Product.StoreId}/products?pageSize=51"))
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        using (var response = await admin.GetAsync(route + "/audit?page=0"))
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        await using var read = Database.CreateContext();
        var product = await read.Set<Product>().SingleAsync(value => value.Id == setup.Product.Id);
        Assert.False(product.IsHidden);
        Assert.Equal(setup.Product.RowVersion, Convert.ToBase64String(product.RowVersion));
        Assert.False(await read.Set<AuditEntry>().AnyAsync(value => value.Operation.StartsWith("Product.Admin.")));
    }

    [Theory]
    [InlineData("pending", ErrorKind.Forbidden)]
    [InlineData("merchant-suspended", ErrorKind.Forbidden)]
    [InlineData("store-hidden", ErrorKind.Forbidden)]
    [InlineData("store-suspended", ErrorKind.Forbidden)]
    [InlineData("unconfirmed", ErrorKind.Conflict)]
    [InlineData("identity-deleted", ErrorKind.Conflict)]
    [InlineData("category-inactive", ErrorKind.Validation)]
    public async Task Admin_publication_cannot_bypass_live_owner_store_or_category_eligibility(string state, ErrorKind expected)
    {
        var setup = await SetupAsync(published: state != "pending", approved: state != "pending");
        ProductDto hidden;
        await using (var context = Database.CreateContext())
            hidden = (await Administration(context).ModerateAsync(setup.Seed.Admin.Id, setup.Product.Id, ProductAdminAction.Hide, new(setup.Product.RowVersion, "review hold"), default)).Value;
        await using (var context = Database.CreateContext())
        {
            if (state == "merchant-suspended")
            {
                var account = await context.Set<MerchantAccount>().SingleAsync(value => value.UserId == setup.Seed.Owner.Id);
                Assert.True(account.TrySuspend());
                account.RecordReview(setup.Seed.Admin.Id, "test suspension", Clock.GetUtcNow());
            }

            if (state is "store-hidden" or "store-suspended")
                Assert.True((await context.Set<Store>().SingleAsync(value => value.Id == setup.Product.StoreId)).TryModerate(state == "store-hidden" ? StoreModerationAction.Hide : StoreModerationAction.Suspend, "store restriction"));
            if (state == "unconfirmed")
                (await context.Set<ApplicationUser>().SingleAsync(value => value.Id == setup.Seed.Owner.Id)).EmailConfirmed = false;
            if (state == "identity-deleted")
                (await context.Set<ApplicationUser>().SingleAsync(value => value.Id == setup.Seed.Owner.Id)).MarkDeleted();
            if (state == "category-inactive")
                (await context.Set<Category>().SingleAsync(value => value.Id == setup.Seed.Category.Id)).SetActive(false);
            await context.SaveChangesAsync();
        }

        await using (var context = Database.CreateContext())
            Assert.Equal(expected, (await Administration(context).ModerateAsync(setup.Seed.Admin.Id, hidden.Id, ProductAdminAction.Publish, new(hidden.RowVersion, "attempt publication"), default)).Error?.Kind);
        using var guest = Factory.CreateHttpsClient();
        using (var response = await guest.GetAsync($"/api/v1/products/{hidden.Id}"))
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        using (var response = await guest.GetAsync($"/api/v1/products/{hidden.Id}/images/{hidden.Images[0].Id}/thumbnail"))
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        await using var read = Database.CreateContext();
        Assert.True((await read.Set<Product>().SingleAsync(value => value.Id == hidden.Id)).IsHidden);
        Assert.False(await read.Set<AuditEntry>().AnyAsync(value => value.TargetId == hidden.Id && value.Operation == "Product.Admin.Publish"));
    }

    private static async Task<ProductDto> PutAsync(HttpClient client, string route, object value)
    {
        using var request = new HttpRequestMessage(HttpMethod.Put, route)
        {
            Content = JsonContent.Create(value)
        };
        await BrowserRequests.AddCsrfAsync(client, request);
        using var response = await client.SendAsync(request);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<ProductDto>())!;
    }

    private static async Task<ProductDto> PostAsync(HttpClient client, string route, object value)
    {
        using var response = await client.PostBrowserJsonAsync(route, value);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<ProductDto>())!;
    }
}
