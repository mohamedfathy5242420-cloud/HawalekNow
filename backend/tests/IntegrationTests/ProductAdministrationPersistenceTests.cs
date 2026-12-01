using System.Text.Json;
using HawalekNow.Application.Modules.Catalog;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Shared.Auditing;
using HawalekNow.Infrastructure.Modules.Identity;
using HawalekNow.Infrastructure.Shared.Messaging;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace HawalekNow.IntegrationTests;

public sealed class ProductAdministrationPersistenceTests : ProductAdministrationFixture
{
    [Theory]
    [InlineData("Create")]
    [InlineData("Edit")]
    [InlineData("Listing")]
    [InlineData("Image")]
    [InlineData("Hide")]
    [InlineData("Publish")]
    [InlineData("Delete")]
    [InlineData("Restore")]
    public async Task Every_admin_write_rolls_back_actual_SQL_content_versions_audit_and_intents_together(string action)
    {
        var setup = await SetupAsync(); var product = setup.Product; var actor = setup.Seed.Admin.Id;
        if (action == "Restore") product = await DeleteAsync(setup.Seed.Owner.Id, product);
        if (action == "Publish")
        { await using var context = Database.CreateContext(); product = (await Administration(context).ModerateAsync(actor, product.Id, ProductAdminAction.Hide, new(product.RowVersion, "review hold"), default)).Value; }
        var before = await SnapshotAsync(); var fileNames = Directory.EnumerateFiles(Root, "*.png").Order(StringComparer.Ordinal).ToArray();
        Guid[] auditIds; await using (var context = Database.CreateContext()) auditIds = await context.Set<AuditEntry>().Select(value => value.Id).ToArrayAsync();
        var fault = new FailAfterAdminSave(auditIds, before); Result<ProductDto> result;
        await using (var context = Context(fault))
        {
            var admin = Administration(context); var write = new AdminProductVersionWrite(product.RowVersion, "test reason");
            result = action switch
            {
                "Create" => await admin.CreateAsync(actor, product.StoreId, new(new("new product", "details", CategoryId: product.CategoryId), "test reason"), default),
                "Edit" => await admin.UpdateAsync(actor, product.Id, new(new(product.RowVersion, "edited product", "details", CategoryId: product.CategoryId), "test reason"), default),
                "Listing" => await admin.SaveListingAsync(actor, product.Id, product.Listings[0].BranchId, new(new(product.RowVersion, 77, "Limited", product.Listings[0].RowVersion), "test reason"), default),
                "Image" => await admin.UploadImageAsync(actor, product.Id, product.RowVersion, new MemoryStream(StorageTestImages.Png(7, 3)), "test reason", default),
                _ => await admin.ModerateAsync(actor, product.Id, Enum.Parse<ProductAdminAction>(action), write, default)
            };
        }
        Assert.True(fault.SawSavedContentAndAudit); Assert.Equal(ErrorKind.Conflict, result.Error?.Kind);
        Assert.Equal(before, await SnapshotAsync()); Assert.Equal(fileNames, Directory.EnumerateFiles(Root, "*.png").Order(StringComparer.Ordinal).ToArray());
        foreach (var image in product.Images) { Assert.NotNull(await Files.ReadImageAsync((await KeysAsync(image.Id)).DisplayKey, default)); Assert.NotNull(await Files.ReadImageAsync((await KeysAsync(image.Id)).ThumbnailKey, default)); }
    }

    [Fact]
    public async Task Concurrent_admin_hide_and_merchant_edit_share_owner_lock_and_one_version_wins_with_one_audit()
    {
        var setup = await SetupAsync(); int before;
        await using (var context = Database.CreateContext()) before = await context.Set<AuditEntry>().CountAsync(value => value.TargetId == setup.Product.Id);
        await using var adminContext = Database.CreateContext(); await using var ownerContext = Database.CreateContext();
        var adminTask = Administration(adminContext).ModerateAsync(setup.Seed.Admin.Id, setup.Product.Id, ProductAdminAction.Hide, new(setup.Product.RowVersion, "review hold"), default);
        var ownerTask = ProductPublicationTestData.Service(ownerContext, Clock).UpdateAsync(setup.Seed.Owner.Id, setup.Product.Id,
            new(setup.Product.RowVersion, "merchant edit", "details", CategoryId: setup.Product.CategoryId), default);
        var results = await Task.WhenAll(adminTask, ownerTask); Assert.Single(results, value => value.IsSuccess); Assert.Single(results, value => value.Error?.Kind == ErrorKind.Conflict);
        await using var read = Database.CreateContext(); var product = await read.Set<Product>().SingleAsync(value => value.Id == setup.Product.Id);
        Assert.NotEqual(setup.Product.RowVersion, Convert.ToBase64String(product.RowVersion)); Assert.Equal(Clock.GetUtcNow(), product.LastUpdatedAt);
        Assert.Equal(before + 1, await read.Set<AuditEntry>().CountAsync(value => value.TargetId == product.Id)); Assert.Equal(results[0].IsSuccess, product.IsHidden);
    }

    [Fact]
    public async Task Admin_revocation_committed_while_mutation_waits_is_rechecked_inside_the_actual_transaction()
    {
        var setup = await SetupAsync();
        await using var locked = Database.CreateContext(); await using var transaction = await locked.BeginAsync(); await new IdentityStateLock(locked).AcquireAsync(setup.Seed.Admin.Id, default);
        var user = await locked.Set<ApplicationUser>().SingleAsync(value => value.Id == setup.Seed.Admin.Id); user.EmailConfirmed = false; await locked.SaveChangesAsync();
        await using var context = Database.CreateContext(); var mutation = Administration(context).ModerateAsync(setup.Seed.Admin.Id, setup.Product.Id, ProductAdminAction.Hide, new(setup.Product.RowVersion, "review hold"), default);
        await Task.Delay(100); Assert.False(mutation.IsCompleted); await transaction.CommitAsync(); Assert.Equal(ErrorKind.Forbidden, (await mutation).Error?.Kind);
        await using var read = Database.CreateContext(); Assert.False((await read.Set<Product>().SingleAsync(value => value.Id == setup.Product.Id)).IsHidden);
        Assert.False(await read.Set<AuditEntry>().AnyAsync(value => value.TargetId == setup.Product.Id && value.Operation == "Product.Admin.Hide"));
    }

    private async Task<ProductImage> KeysAsync(Guid id)
    { await using var context = Database.CreateContext(); return await context.Set<ProductImage>().AsNoTracking().SingleAsync(value => value.Id == id); }
    private async Task<string> SnapshotAsync()
    { await using var context = Database.CreateContext(); return await SnapshotAsync(context); }
    private static async Task<string> SnapshotAsync(HawalekDbContext context) => JsonSerializer.Serialize(new
    {
        Products = await context.Set<Product>().AsNoTracking().Include(value => value.Images).OrderBy(value => value.Id).ToArrayAsync(),
        Listings = await context.Set<ProductListing>().AsNoTracking().OrderBy(value => value.Id).ToArrayAsync(),
        Audit = await context.Set<AuditEntry>().AsNoTracking().OrderBy(value => value.Id).ToArrayAsync(),
        Outbox = await context.Set<OutboxMessage>().AsNoTracking().OrderBy(value => value.Id).Select(value => new { value.Id, value.Kind }).ToArrayAsync()
    });
    private sealed class FailAfterAdminSave(Guid[] beforeIds, string before) : SaveChangesInterceptor
    {
        public bool SawSavedContentAndAudit { get; private set; }
        public override async ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
        {
            var context = (HawalekDbContext)eventData.Context!;
            var audit = await context.Set<AuditEntry>().AsNoTracking().SingleAsync(value => !beforeIds.Contains(value.Id), cancellationToken);
            SawSavedContentAndAudit = context.Database.CurrentTransaction is not null && audit.Operation.StartsWith("Product.Admin.", StringComparison.Ordinal) && audit.Reason == "test reason" &&
                await context.Set<Product>().AsNoTracking().AnyAsync(value => value.Id == audit.TargetId, cancellationToken) && before != await SnapshotAsync(context);
            throw new DbUpdateException("Test-only failure after real administrative content and audit SQL.");
        }
    }
}
