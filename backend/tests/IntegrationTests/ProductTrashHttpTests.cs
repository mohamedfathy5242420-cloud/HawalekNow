using System.Net;
using System.Net.Http.Json;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Modules.Identity;
using HawalekNow.Domain.Modules.Merchants;
using HawalekNow.Domain.Shared.Auditing;
using HawalekNow.Infrastructure.Modules.Identity;
using HawalekNow.Infrastructure.Modules.Merchants;
using HawalekNow.Infrastructure.Shared.Messaging;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.IntegrationTests;

public sealed class ProductTrashHttpTests : ProductTrashFixture
{
    [Fact]
    public async Task Delete_list_and_restore_real_images_preserve_content_hide_public_routes_and_block_regular_mutations()
    {
        var setup = await SetupAsync();
        using var owner = Factory.CreateHttpsClient();
        using var guest = Factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(owner, setup.Seed.Owner);
        var route = $"/api/v1/merchants/products/{setup.Product.Id}";
        ProductDto deleted;
        using (var response = await owner.DeleteBrowserAsync(route, new ProductVersionWrite(setup.Product.RowVersion)))
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            deleted = (await response.Content.ReadFromJsonAsync<ProductDto>())!;
        }

        Assert.Equal(Clock.GetUtcNow(), deleted.DeletedAt);
        Assert.Equal(Clock.GetUtcNow().AddDays(30), deleted.PurgeAt);
        Assert.Equal("Published", deleted.Status);
        using (var response = await guest.GetAsync($"/api/v1/products/{deleted.Id}"))
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        foreach (var variant in new[]
        {
            "display",
            "thumbnail"
        }

        )
        {
            using (var response = await guest.GetAsync($"/api/v1/products/{deleted.Id}/images/{deleted.Images[0].Id}/{variant}"))
                Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            using (var response = await owner.GetAsync(route + $"/images/{deleted.Images[0].Id}/{variant}"))
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        using (var response = await owner.GetAsync($"/api/v1/merchants/stores/{setup.Seed.Store.Id}/products/trash?page=1&pageSize=1"))
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.True(response.Headers.CacheControl?.NoStore);
            var trash = (await response.Content.ReadFromJsonAsync<CatalogPage<ProductTrashDto>>())!;
            Assert.Equal(deleted.Id, Assert.Single(trash.Items).Id);
            Assert.False(trash.HasMore);
            var text = await response.Content.ReadAsStringAsync();
            Assert.DoesNotContain("deletionGeneration", text);
            Assert.DoesNotContain("scheduledPurgeJobId", text);
            Assert.DoesNotContain("displayKey", text);
        }

        using (var request = new HttpRequestMessage(HttpMethod.Put, route)
        {
            Content = JsonContent.Create(new ProductUpdateWrite(deleted.RowVersion, "not allowed", "details", CategoryId: deleted.CategoryId))
        }

        )
        {
            await BrowserRequests.AddCsrfAsync(owner, request);
            using var response = await owner.SendAsync(request);
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        using (var response = await owner.PostBrowserJsonAsync(route + "/publish", new ProductVersionWrite(deleted.RowVersion)))
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        using (var response = await owner.DeleteBrowserAsync(route + $"/images/{deleted.Images[0].Id}", new ProductVersionWrite(deleted.RowVersion)))
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        using (var response = await owner.PostBrowserJsonAsync(route + "/restore", new ProductVersionWrite(setup.Product.RowVersion)))
            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Clock.Advance(TimeSpan.FromDays(29));
        await using (var context = Database.CreateContext())
            Assert.Equal(0, await new LogoReconciliationJob(Files, StoreTestData.LogoCleanup(context, Files), Clock).RunAsync(default));
        await MerchantTestAccounts.LoginAsync(owner, setup.Seed.Owner);
        using (var response = await owner.PostBrowserJsonAsync(route + "/restore", new ProductVersionWrite(deleted.RowVersion)))
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var restored = (await response.Content.ReadFromJsonAsync<ProductDto>())!;
            Assert.Null(restored.DeletedAt);
            Assert.Equal("Published", restored.Status);
            Assert.Equal(deleted.Images.ToArray(), restored.Images.ToArray());
        }

        using (var response = await guest.GetAsync($"/api/v1/products/{deleted.Id}"))
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using (var response = await guest.GetAsync($"/api/v1/products/{deleted.Id}/images/{deleted.Images[0].Id}/display"))
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        await using var read = Database.CreateContext();
        Assert.Single(await read.Set<AuditEntry>().Where(value => value.TargetId == deleted.Id && value.Operation == "Product.Delete").ToArrayAsync());
        Assert.Single(await read.Set<AuditEntry>().Where(value => value.TargetId == deleted.Id && value.Operation == "Product.Restore").ToArrayAsync());
        Assert.False(await read.Set<OutboxMessage>().AnyAsync(value => value.Kind == HawalekNow.Infrastructure.Shared.Storage.StoredImageDeleteHandler.KindName));
    }

    [Fact]
    public async Task Restore_revalidates_content_and_current_store_visibility_without_publishing_incompatible_content()
    {
        var setup = await SetupAsync();
        var deleted = await DeleteAsync(setup.Seed.Owner.Id, setup.Product);
        await using (var context = Database.CreateContext())
        {
            (await context.Set<Category>().SingleAsync(value => value.Id == setup.Seed.Category.Id)).SetActive(false);
            await context.SaveChangesAsync();
        }

        var restored = await RestoreAsync(setup.Seed.Owner.Id, deleted);
        Assert.True(restored.IsSuccess);
        Assert.Equal("Draft", restored.Value.Status);
        Assert.Null(restored.Value.DeletedAt);
        using var guest = Factory.CreateHttpsClient();
        using (var response = await guest.GetAsync($"/api/v1/products/{deleted.Id}"))
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        await using (var context = Database.CreateContext())
        {
            (await context.Set<Category>().SingleAsync(value => value.Id == setup.Seed.Category.Id)).SetActive(true);
            await context.SaveChangesAsync();
        }

        using var stillDraft = await guest.GetAsync($"/api/v1/products/{deleted.Id}");
        Assert.Equal(HttpStatusCode.NotFound, stillDraft.StatusCode);
    }

    [Fact]
    public async Task Restoring_hidden_store_content_does_not_clear_store_hide_or_bypass_direct_image_visibility()
    {
        var setup = await SetupAsync();
        var deleted = await DeleteAsync(setup.Seed.Owner.Id, setup.Product);
        await using (var context = Database.CreateContext())
        {
            Assert.True((await context.Set<Store>().SingleAsync(value => value.Id == setup.Seed.Store.Id)).TryModerate(StoreModerationAction.Hide, "hidden store"));
            await context.SaveChangesAsync();
        }

        var result = await RestoreAsync(setup.Seed.Owner.Id, deleted);
        Assert.True(result.IsSuccess);
        Assert.Null(result.Value.DeletedAt);
        using var guest = Factory.CreateHttpsClient();
        using var response = await guest.GetAsync($"/api/v1/products/{deleted.Id}/images/{deleted.Images[0].Id}/thumbnail");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        await using var read = Database.CreateContext();
        Assert.True((await read.Set<Store>().SingleAsync(value => value.Id == setup.Seed.Store.Id)).IsHidden);
    }

    [Fact]
    public async Task Pending_owner_can_delete_and_restore_Draft_but_other_owner_missing_cookie_CSRF_and_bad_paging_are_rejected()
    {
        var setup = await SetupAsync(published: false, approved: false, images: 0);
        var other = await MerchantTestAccounts.CreateAsync(Factory, AccountType.Merchant);
        using var owner = Factory.CreateHttpsClient();
        using var stranger = Factory.CreateHttpsClient();
        using var guest = Factory.CreateHttpsClient();
        await MerchantTestAccounts.LoginAsync(owner, setup.Seed.Owner);
        await MerchantTestAccounts.LoginAsync(stranger, other);
        var route = $"/api/v1/merchants/products/{setup.Product.Id}";
        var version = new ProductVersionWrite(setup.Product.RowVersion);
        using (var response = await guest.DeleteBrowserAsync(route, version))
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        using (var request = new HttpRequestMessage(HttpMethod.Delete, route)
        {
            Content = JsonContent.Create(version)
        }

        )
        {
            using var response = await owner.SendAsync(request);
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        using (var response = await stranger.DeleteBrowserAsync(route, version))
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        using (var response = await owner.GetAsync($"/api/v1/merchants/stores/{setup.Seed.Store.Id}/products/trash?pageSize=51"))
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var deleted = await DeleteAsync(setup.Seed.Owner.Id, setup.Product);
        using (var response = await stranger.PostBrowserJsonAsync(route + "/restore", new ProductVersionWrite(deleted.RowVersion)))
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var restored = await RestoreAsync(setup.Seed.Owner.Id, deleted);
        Assert.True(restored.IsSuccess);
        Assert.Equal("Draft", restored.Value.Status);
        Assert.Null(restored.Value.DeletedAt);
    }

    [Fact]
    public async Task Suspended_or_identity_deleted_owner_cannot_restore_through_direct_service()
    {
        var setup = await SetupAsync();
        var deleted = await DeleteAsync(setup.Seed.Owner.Id, setup.Product);
        await using (var context = Database.CreateContext())
        {
            Assert.True((await context.Set<Store>().SingleAsync(value => value.Id == setup.Seed.Store.Id)).TryModerate(StoreModerationAction.Suspend, "suspended store"));
            await context.SaveChangesAsync();
        }

        Assert.Equal(HawalekNow.Application.Shared.Results.ErrorKind.Forbidden, (await RestoreAsync(setup.Seed.Owner.Id, deleted)).Error?.Kind);
        await using (var context = Database.CreateContext())
        {
            Assert.True((await context.Set<Store>().SingleAsync(value => value.Id == setup.Seed.Store.Id)).TryModerate(StoreModerationAction.Resume, "resumed"));
            (await context.Set<ApplicationUser>().SingleAsync(value => value.Id == setup.Seed.Owner.Id)).MarkDeleted();
            await context.SaveChangesAsync();
        }

        Assert.Equal(HawalekNow.Application.Shared.Results.ErrorKind.Forbidden, (await RestoreAsync(setup.Seed.Owner.Id, deleted)).Error?.Kind);
    }
}
