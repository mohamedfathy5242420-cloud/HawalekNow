using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Infrastructure.Modules.Catalog;
using HawalekNow.Infrastructure.Modules.Identity;
using HawalekNow.Infrastructure.Modules.Merchants;
using HawalekNow.Infrastructure.Shared.Messaging;
using HawalekNow.Infrastructure.Shared.Storage;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace HawalekNow.IntegrationTests;

public sealed class ProductTrashPersistenceTests : ProductTrashFixture
{
    [Fact]
    public async Task Trash_migration_down_and_up_preserve_existing_S07_products_images_listings_versions_and_files()
    {
        var setup = await SetupAsync();
        ProductImage before;
        await using (var context = Database.CreateContext())
            before = await context.Set<ProductImage>().AsNoTracking().SingleAsync(value => value.ProductId == setup.Product.Id);
        await using (var context = Database.CreateContext())
        {
            var migrator = context.GetService<IMigrator>();
            await migrator.MigrateAsync("20261129080616_P05ProductListings");
            Assert.DoesNotContain("20261130102106_P05ProductTrash", await context.Database.GetAppliedMigrationsAsync());
            Assert.Equal(setup.Product.Name, await context.Database.SqlQuery<string>($"SELECT [Name] AS [Value] FROM [catalog].[Products] WHERE [Id]={setup.Product.Id}").SingleAsync());
            Assert.Equal(1, await context.Database.SqlQuery<int>($"SELECT COUNT(*) AS [Value] FROM [catalog].[ProductImages] WHERE [ProductId]={setup.Product.Id}").SingleAsync());
            Assert.Equal(setup.Product.Listings[0].Price, await context.Database.SqlQuery<decimal>($"SELECT [Price] AS [Value] FROM [catalog].[ProductListings] WHERE [ProductId]={setup.Product.Id}").SingleAsync());
            await migrator.MigrateAsync();
            Assert.Contains("20261130102106_P05ProductTrash", await context.Database.GetAppliedMigrationsAsync());
            context.ChangeTracker.Clear();
            var product = await context.Set<Product>().Include(value => value.Images).SingleAsync(value => value.Id == setup.Product.Id);
            Assert.Equal(setup.Product.RowVersion, Convert.ToBase64String(product.RowVersion));
            Assert.Null(product.DeletedAt);
            Assert.Equal(ProductStatus.Published, product.Status);
            Assert.Equal(before.DisplayKey, product.Images.Single().DisplayKey);
            Assert.Equal(before.ThumbnailKey, product.Images.Single().ThumbnailKey);
            Assert.False(context.Database.HasPendingModelChanges());
        }

        Assert.NotNull(await Files.ReadImageAsync(before.DisplayKey, default));
        Assert.NotNull(await Files.ReadImageAsync(before.ThumbnailKey, default));
    }

    [Fact]
    public async Task SQL_rejects_partial_deletion_null_deadline_wrong_window_zero_generation_and_unowned_schedule()
    {
        var setup = await SetupAsync();
        var now = Clock.GetUtcNow();
        var generation = Guid.NewGuid();
        await using var context = Database.CreateContext();
        var noDeadline = await Assert.ThrowsAsync<SqlException>(() => context.Database.ExecuteSqlInterpolatedAsync($"UPDATE [catalog].[Products] SET [DeletedAt]={now},[PurgeAt]={(DateTimeOffset?)null},[DeletionGeneration]={generation},[DeletedBy]={setup.Seed.Owner.Id} WHERE [Id]={setup.Product.Id}"));
        Assert.Equal(547, noDeadline.Number);
        var wrongWindow = await Assert.ThrowsAsync<SqlException>(() => context.Database.ExecuteSqlInterpolatedAsync($"UPDATE [catalog].[Products] SET [DeletedAt]={now},[PurgeAt]={now.AddDays(29)},[DeletionGeneration]={generation},[DeletedBy]={setup.Seed.Owner.Id} WHERE [Id]={setup.Product.Id}"));
        Assert.Equal(547, wrongWindow.Number);
        var noGeneration = await Assert.ThrowsAsync<SqlException>(() => context.Database.ExecuteSqlInterpolatedAsync($"UPDATE [catalog].[Products] SET [DeletedAt]={now},[PurgeAt]={now.AddDays(30)},[DeletionGeneration]={Guid.Empty},[DeletedBy]={setup.Seed.Owner.Id} WHERE [Id]={setup.Product.Id}"));
        Assert.Equal(547, noGeneration.Number);
        var noActor = await Assert.ThrowsAsync<SqlException>(() => context.Database.ExecuteSqlInterpolatedAsync($"UPDATE [catalog].[Products] SET [DeletedAt]={now},[PurgeAt]={now.AddDays(30)},[DeletionGeneration]={generation},[DeletedBy]={Guid.Empty} WHERE [Id]={setup.Product.Id}"));
        Assert.Equal(547, noActor.Number);
        var orphanSchedule = await Assert.ThrowsAsync<SqlException>(() => context.Database.ExecuteSqlInterpolatedAsync($"UPDATE [catalog].[Products] SET [ScheduledPurgeJobId]={"unowned-job"} WHERE [Id]={setup.Product.Id}"));
        Assert.Equal(547, orphanSchedule.Number);
        var after = await context.Set<Product>().AsNoTracking().SingleAsync(value => value.Id == setup.Product.Id);
        Assert.Null(after.DeletedAt);
        Assert.Null(after.PurgeAt);
        Assert.Null(after.DeletionGeneration);
        Assert.Equal(setup.Product.RowVersion, Convert.ToBase64String(after.RowVersion));
    }

    [Fact]
    public async Task Maintenance_and_account_cleanup_contracts_require_existing_outer_transaction_and_never_start_one()
    {
        var setup = await SetupAsync();
        await using var context = Database.CreateContext();
        var maintenance = new StoreContentMaintenance(context, new AccountAccess(context, new IdentityStateLock(context)));
        var cleanup = new ProductAccountFiles(context, new StoredImageDeletionIntents(new OutboxWriter(context, Clock), Protection), Clock);
        await Assert.ThrowsAsync<InvalidOperationException>(() => maintenance.LockOwnerInsideTransactionAsync(setup.Seed.Store.Id, default));
        await Assert.ThrowsAsync<InvalidOperationException>(() => cleanup.QueueBeforeStorePurgeInsideTransactionAsync(setup.Seed.Owner.Id, [setup.Seed.Store.Id], default));
        Assert.Null(context.Database.CurrentTransaction);
        await using var transaction = await context.BeginAsync();
        Assert.Equal(setup.Seed.Owner.Id, await maintenance.LockOwnerInsideTransactionAsync(setup.Seed.Store.Id, default));
        Assert.Equal(1, await cleanup.QueueBeforeStorePurgeInsideTransactionAsync(setup.Seed.Owner.Id, [setup.Seed.Store.Id], default));
        Assert.True(context.ChangeTracker.HasChanges());
        Assert.NotNull(context.Database.CurrentTransaction);
        // No Save/Commit inside either contract: all staged intents/audit disappear with the outer rollback.
    }
}
