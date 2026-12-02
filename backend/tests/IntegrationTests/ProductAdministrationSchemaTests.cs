using System.Data.Common;
using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Shared.Auditing;
using HawalekNow.Infrastructure.Modules.Catalog;
using HawalekNow.Infrastructure.Shared.Messaging;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using FailAfterCommit = HawalekNow.IntegrationTests.Fixtures.ProductAdministrationSchema.FailAfterCommit;

namespace HawalekNow.IntegrationTests;

public sealed class ProductAdministrationSchemaTests : ProductAdministrationFixture
{
    [Fact]
    public async Task Admin_delete_schedules_for_actual_owner_restoration_fences_old_job_and_final_purge_preserves_admin_actor()
    {
        var setup = await SetupAsync();
        ProductDto deleted;
        Guid oldGeneration;
        await using (var context = Database.CreateContext())
        {
            deleted = (await Administration(context).ModerateAsync(setup.Seed.Admin.Id, setup.Product.Id, ProductAdminAction.Delete, new(setup.Product.RowVersion, "administrative deletion"), default)).Value;
            oldGeneration = (await context.Set<Product>().SingleAsync(value => value.Id == deleted.Id)).DeletionGeneration!.Value;
            var schedule = await context.Set<OutboxMessage>().SingleAsync(value => value.Kind == ProductDeletionScheduleHandler.KindName);
            Assert.Equal(setup.Seed.Owner.Id, schedule.SubjectId);
            Assert.NotEqual(setup.Seed.Admin.Id, schedule.SubjectId);
        }

        ProductDto restored;
        await using (var context = Database.CreateContext())
            restored = (await Administration(context).ModerateAsync(setup.Seed.Admin.Id, deleted.Id, ProductAdminAction.Restore, new(deleted.RowVersion, "restoration checked"), default)).Value;
        Clock.Advance(TimeSpan.FromDays(31));
        await PurgeAsync(restored.Id, oldGeneration);
        Assert.Null((await OwnAsync(setup.Seed.Owner.Id, restored.Id)).DeletedAt);
        Assert.Equal(2, Directory.EnumerateFiles(Root, "*.png").Count());
        Guid currentGeneration;
        await using (var context = Database.CreateContext())
        {
            var second = await Administration(context).ModerateAsync(setup.Seed.Admin.Id, restored.Id, ProductAdminAction.Delete, new(restored.RowVersion, "new administrative deletion"), default);
            Assert.True(second.IsSuccess);
            currentGeneration = (await context.Set<Product>().SingleAsync(value => value.Id == restored.Id)).DeletionGeneration!.Value;
            Assert.NotEqual(oldGeneration, currentGeneration);
        }

        Clock.Advance(TimeSpan.FromDays(30));
        await PurgeAsync(restored.Id, currentGeneration);
        await using (var context = Database.CreateContext())
        {
            Assert.False(await context.Set<Product>().AnyAsync(value => value.Id == restored.Id));
            var audit = await context.Set<AuditEntry>().SingleAsync(value => value.TargetId == restored.Id && value.Operation == "Product.Purge");
            Assert.Equal(setup.Seed.Admin.Id, audit.ActorId);
            Assert.Equal(2, Directory.EnumerateFiles(Root, "*.png").Count());
            var history = await Administration(context).AuditAsync(setup.Seed.Admin.Id, restored.Id, 1, 50, default);
            Assert.True(history.IsSuccess);
            Assert.Equal(2, history.Value.Items.Count(value => value.Operation == "Product.Admin.Delete"));
            Assert.Contains(history.Value.Items, value => value.Operation == "Product.Admin.Restore");
        }

        await PumpAsync();
        Assert.Empty(Directory.EnumerateFiles(Root, "*.png"));
    }

    [Fact]
    public async Task Admin_can_prepare_pending_merchant_Draft_but_cannot_publish_incomplete_content_or_use_another_stores_branch()
    {
        var setup = await SetupAsync(published: false, approved: false, images: 0);
        var other = await ProductPublicationTestData.CreateAsync(Database, Factory, images: 0);
        await using var context = Database.CreateContext();
        var admin = Administration(context);
        var created = await admin.CreateAsync(setup.Seed.Admin.Id, setup.Product.StoreId, new(new("admin draft", "a", CategoryId: setup.Product.CategoryId), "on behalf"), default);
        Assert.True(created.IsSuccess);
        Assert.Equal("Draft", created.Value.Status);
        Assert.Empty(created.Value.Images);
        Assert.Empty(created.Value.Listings);
        Assert.Equal(ErrorKind.Validation, (await admin.SaveListingAsync(setup.Seed.Admin.Id, created.Value.Id, other.Branches[0].Id, new(new(created.Value.RowVersion, 1, "Available"), "wrong store"), default)).Error?.Kind);
        Assert.Equal(ErrorKind.Forbidden, (await admin.ModerateAsync(setup.Seed.Admin.Id, created.Value.Id, ProductAdminAction.Publish, new(created.Value.RowVersion, "ineligible owner"), default)).Error?.Kind);
        var incomplete = await admin.CreateAsync(other.Admin.Id, other.Store.Id, new(new("incomplete", "a", CategoryId: other.Category.Id), "on behalf"), default);
        Assert.True(incomplete.IsSuccess);
        Assert.Equal(ErrorKind.Validation, (await admin.ModerateAsync(other.Admin.Id, incomplete.Value.Id, ProductAdminAction.Publish, new(incomplete.Value.RowVersion, "missing images and branches"), default)).Error?.Kind);
        Assert.Equal(2, await context.Set<AuditEntry>().CountAsync(value => value.Operation == "Product.Admin.CreateDraft"));
    }

    [Fact]
    public async Task SQL_visibility_constraints_and_reversible_migration_preserve_S08_Trash_generation_images_and_versions()
    {
        var setup = await SetupAsync();
        var deleted = await DeleteAsync(setup.Seed.Owner.Id, setup.Product);
        Guid? generation;
        await using (var context = Database.CreateContext())
        {
            generation = (await context.Set<Product>().SingleAsync(value => value.Id == deleted.Id)).DeletionGeneration;
            foreach (var reason in new string?[]
            {
                null,
                "",
                "  "
            }

            )
            {
                var error = await Assert.ThrowsAsync<SqlException>(() => context.Database.ExecuteSqlInterpolatedAsync($"UPDATE [catalog].[Products] SET [IsHidden]=1,[HiddenReason]={reason} WHERE [Id]={deleted.Id}"));
                Assert.Equal(547, error.Number);
            }

            var dangling = await Assert.ThrowsAsync<SqlException>(() => context.Database.ExecuteSqlInterpolatedAsync($"UPDATE [catalog].[Products] SET [IsHidden]=0,[HiddenReason]={"dangling reason"} WHERE [Id]={deleted.Id}"));
            Assert.Equal(547, dangling.Number);
            var migrator = context.GetService<IMigrator>();
            await migrator.MigrateAsync("20261130102106_P05ProductTrash");
            Assert.Equal(generation, await context.Database.SqlQuery<Guid?>($"SELECT [DeletionGeneration] AS [Value] FROM [catalog].[Products] WHERE [Id]={deleted.Id}").SingleAsync());
            Assert.Equal(deleted.PurgeAt, await context.Database.SqlQuery<DateTimeOffset?>($"SELECT [PurgeAt] AS [Value] FROM [catalog].[Products] WHERE [Id]={deleted.Id}").SingleAsync());
            await migrator.MigrateAsync();
            context.ChangeTracker.Clear();
            var product = await context.Set<Product>().Include(value => value.Images).SingleAsync(value => value.Id == deleted.Id);
            Assert.False(context.Database.HasPendingModelChanges());
            Assert.False(product.IsHidden);
            Assert.Null(product.HiddenReason);
            Assert.Equal(generation, product.DeletionGeneration);
            Assert.Equal(deleted.RowVersion, Convert.ToBase64String(product.RowVersion));
            Assert.Single(product.Images);
            foreach (var image in product.Images)
            {
                Assert.NotNull(await Files.ReadImageAsync(image.DisplayKey, default));
                Assert.NotNull(await Files.ReadImageAsync(image.ThumbnailKey, default));
            }
        }
    }

    [Fact]
    public async Task Lost_commit_acknowledgement_on_admin_upload_keeps_the_committed_photo_and_its_atomic_audit()
    {
        var setup = await SetupAsync();
        await using (var context = Context(new FailAfterCommit()))
        {
            var result = await Administration(context).UploadImageAsync(setup.Seed.Admin.Id, setup.Product.Id, setup.Product.RowVersion, new MemoryStream(StorageTestImages.Png(8, 4)), "photo correction", default);
            Assert.Equal(ErrorKind.Unavailable, result.Error?.Kind);
        }

        await using var read = Database.CreateContext();
        var product = await read.Set<Product>().Include(value => value.Images).SingleAsync(value => value.Id == setup.Product.Id);
        Assert.Equal(2, product.Images.Count);
        Assert.Single(await read.Set<AuditEntry>().Where(value => value.TargetId == product.Id && value.Operation == "Product.Admin.Image.Add" && value.ActorId == setup.Seed.Admin.Id && value.Reason == "photo correction").ToArrayAsync());
        foreach (var image in product.Images)
        {
            Assert.NotNull(await Files.ReadImageAsync(image.DisplayKey, default));
            Assert.NotNull(await Files.ReadImageAsync(image.ThumbnailKey, default));
        }
    }
}
