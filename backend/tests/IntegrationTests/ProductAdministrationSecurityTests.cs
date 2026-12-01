using System.Net;
using HawalekNow.Application.Modules.Catalog;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Application.Shared.Storage;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Modules.Identity;
using HawalekNow.Domain.Shared.Auditing;
using HawalekNow.Infrastructure.Modules.Identity;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.IntegrationTests;

public sealed class ProductAdministrationSecurityTests : ProductAdministrationFixture
{
    [Theory]
    [InlineData("Merchant")]
    [InlineData("Customer")]
    [InlineData("Unconfirmed")]
    [InlineData("Suspended")]
    [InlineData("Deleted")]
    public async Task Every_direct_admin_port_rejects_non_admin_or_currently_ineligible_identity_without_audit_or_file_changes(string state)
    {
        var setup = await SetupAsync(); var actor = setup.Seed.Admin;
        if (state == "Merchant") actor = setup.Seed.Owner;
        if (state == "Customer") actor = await MerchantTestAccounts.CreateAsync(Factory, AccountType.Customer);
        using var client = Factory.CreateHttpsClient(); await MerchantTestAccounts.LoginAsync(client, actor);
        if (state is "Unconfirmed" or "Suspended" or "Deleted")
        {
            await using var context = Database.CreateContext(); var identity = await context.Set<ApplicationUser>().SingleAsync(value => value.Id == actor.Id);
            if (state == "Unconfirmed") identity.EmailConfirmed = false;
            else context.Entry(identity).Property(value => value.AccessStatus).CurrentValue = state == "Suspended" ? AccountAccessStatus.Suspended : AccountAccessStatus.Deleted;
            await context.SaveChangesAsync();
        }
        await using (var context = Database.CreateContext())
        {
            var admin = Administration(context); var id = setup.Product.Id; var version = new AdminProductVersionWrite(setup.Product.RowVersion, "valid reason");
            var results = new List<Result<ProductDto>>
            {
                await admin.CreateAsync(actor.Id, setup.Product.StoreId, new(new("name", "details", CategoryId: setup.Product.CategoryId), "valid reason"), default),
                await admin.UpdateAsync(actor.Id, id, new(new(setup.Product.RowVersion, "name", "details", CategoryId: setup.Product.CategoryId), "valid reason"), default),
                await admin.SaveListingAsync(actor.Id, id, setup.Product.Listings[0].BranchId, new(new(setup.Product.RowVersion, 1, "Available", setup.Product.Listings[0].RowVersion), "valid reason"), default),
                await admin.RemoveListingAsync(actor.Id, id, setup.Product.Listings[0].BranchId, new(new(setup.Product.RowVersion, setup.Product.Listings[0].RowVersion), "valid reason"), default),
                await admin.UploadImageAsync(actor.Id, id, setup.Product.RowVersion, new MemoryStream(StorageTestImages.Png()), "valid reason", default),
                await admin.RemoveImageAsync(actor.Id, id, setup.Product.Images[0].Id, version, default),
                await admin.SelectPrimaryImageAsync(actor.Id, id, setup.Product.Images[0].Id, version, default),
                await admin.ReadAsync(actor.Id, id, default)
            };
            foreach (var action in Enum.GetValues<ProductAdminAction>()) results.Add(await admin.ModerateAsync(actor.Id, id, action, version, default));
            Assert.All(results, value => Assert.Equal(ErrorKind.Forbidden, value.Error?.Kind));
            Assert.Equal(ErrorKind.Forbidden, (await admin.ListAsync(actor.Id, setup.Product.StoreId, null, 1, 20, default)).Error?.Kind);
            Assert.Equal(ErrorKind.Forbidden, (await admin.AuditAsync(actor.Id, id, 1, 20, default)).Error?.Kind);
            Assert.Equal(ErrorKind.NotFound, (await admin.ReadImageAsync(actor.Id, id, setup.Product.Images[0].Id, "display", default)).Error?.Kind);
        }
        using (var response = await client.GetAsync($"/api/v1/admin/products/{setup.Product.Id}")) Assert.True(response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden);
        await using var read = Database.CreateContext(); Assert.Equal(setup.Product.RowVersion, Convert.ToBase64String((await read.Set<Product>().SingleAsync(value => value.Id == setup.Product.Id)).RowVersion));
        Assert.False(await read.Set<AuditEntry>().AnyAsync(value => value.Operation.StartsWith("Product.Admin."))); Assert.Equal(2, Directory.EnumerateFiles(Root, "*.png").Count());
    }

    [Fact]
    public async Task Admin_image_read_rechecks_live_permission_after_actual_file_IO_before_returning_bytes()
    {
        var setup = await SetupAsync(); var files = new RevokeAfterRead(Files, async () =>
        { await using var context = Database.CreateContext(); (await context.Set<ApplicationUser>().SingleAsync(value => value.Id == setup.Seed.Admin.Id)).EmailConfirmed = false; await context.SaveChangesAsync(); });
        await using var read = Database.CreateContext(); Assert.Equal(ErrorKind.NotFound, (await Administration(read, files).ReadImageAsync(setup.Seed.Admin.Id, setup.Product.Id, setup.Product.Images[0].Id, "display", default)).Error?.Kind);
        Assert.True(files.ReadActualBytes); Assert.Equal(2, Directory.EnumerateFiles(Root, "*.png").Count());
    }
    private sealed class RevokeAfterRead(IFileStorage inner, Func<Task> revoke) : IFileStorage
    {
        public bool ReadActualBytes { get; private set; }
        public Task<StoredImage> WriteImageAsync(string key, Stream content, CancellationToken cancellationToken) => inner.WriteImageAsync(key, content, cancellationToken);
        public Task<StoredProductImages> WriteProductImagesAsync(string displayKey, string thumbnailKey, Stream content, CancellationToken cancellationToken) => inner.WriteProductImagesAsync(displayKey, thumbnailKey, content, cancellationToken);
        public async Task<byte[]?> ReadImageAsync(string key, CancellationToken cancellationToken)
        { var bytes = await inner.ReadImageAsync(key, cancellationToken); ReadActualBytes = bytes is { Length: > 0 }; await revoke(); return bytes; }
        public Task DeleteOwnedAsync(string key, CancellationToken cancellationToken) => inner.DeleteOwnedAsync(key, cancellationToken);
        public IAsyncEnumerable<StoredImage> OldImagesAsync(DateTimeOffset olderThan, CancellationToken cancellationToken) => inner.OldImagesAsync(olderThan, cancellationToken);
    }
}
