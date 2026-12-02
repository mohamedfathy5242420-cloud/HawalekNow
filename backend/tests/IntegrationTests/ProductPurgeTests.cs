using Hangfire;
using Hangfire.States;
using Hangfire.Common;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Shared.Auditing;
using HawalekNow.Infrastructure.Modules.Catalog;
using HawalekNow.Infrastructure.Modules.Identity;
using HawalekNow.Infrastructure.Modules.Merchants;
using HawalekNow.Infrastructure.Shared.Messaging;
using HawalekNow.Infrastructure.Shared.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using LoseCreateAcknowledgement = HawalekNow.IntegrationTests.Fixtures.ProductPurge.LoseCreateAcknowledgement;

namespace HawalekNow.IntegrationTests;

public sealed class ProductPurgeTests : ProductTrashFixture
{
    [Fact]
    public async Task Lost_Hangfire_create_acknowledgement_can_duplicate_schedule_but_current_generation_purges_only_once()
    {
        var setup = await SetupAsync();
        var deleted = await DeleteAsync(setup.Seed.Owner.Id, setup.Product);
        OutboxMessage intent;
        Guid generation;
        await using (var context = Database.CreateContext())
        {
            intent = await context.Set<OutboxMessage>().AsNoTracking().SingleAsync(value => value.Kind == ProductDeletionScheduleHandler.KindName);
            generation = (await context.Set<Product>().SingleAsync(value => value.Id == deleted.Id)).DeletionGeneration!.Value;
        }

        var client = Factory.Services.GetRequiredService<IBackgroundJobClient>();
        var lost = new LoseCreateAcknowledgement(client);
        await using (var context = Database.CreateContext())
        {
            var handler = new ProductDeletionScheduleHandler(context, new StoreContentMaintenance(context, new AccountAccess(context, new IdentityStateLock(context))), Protection, lost);
            await Assert.ThrowsAsync<IOException>(() => handler.HandleAsync(intent.Id, intent.ProtectedPayload, default));
        }

        Assert.NotNull(lost.CreatedId);
        await using (var context = Database.CreateContext())
        {
            Assert.Null((await context.Set<Product>().SingleAsync(value => value.Id == deleted.Id)).ScheduledPurgeJobId);
            var handler = new ProductDeletionScheduleHandler(context, new StoreContentMaintenance(context, new AccountAccess(context, new IdentityStateLock(context))), Protection, client);
            await handler.HandleAsync(intent.Id, intent.ProtectedPayload, default);
            await handler.HandleAsync(intent.Id, intent.ProtectedPayload, default);
            var current = (await context.Set<Product>().SingleAsync(value => value.Id == deleted.Id)).ScheduledPurgeJobId;
            Assert.NotNull(current);
            Assert.NotEqual(lost.CreatedId, current);
            Assert.Equal(2, await context.Database.SqlQueryRaw<int>("SELECT COUNT(*) AS [Value] FROM [hangfire].[Job]").SingleAsync());
        }

        Clock.Advance(TimeSpan.FromDays(30));
        await PurgeAsync(deleted.Id, generation);
        await PurgeAsync(deleted.Id, generation);
        await PumpAsync();
        await using var read = Database.CreateContext();
        Assert.Single(await read.Set<AuditEntry>().Where(value => value.TargetId == deleted.Id && value.Operation == "Product.Purge").ToArrayAsync());
        Assert.Equal(2, await read.Set<OutboxMessage>().CountAsync(value => value.Kind == StoredImageDeleteHandler.KindName));
        Assert.Empty(Directory.EnumerateFiles(Root, "*.png"));
    }

    [Fact]
    public async Task SQL_Hangfire_schedule_is_idempotent_survives_host_restart_and_real_duplicate_workers_purge_only_once()
    {
        var setup = await SetupAsync();
        var deleted = await DeleteAsync(setup.Seed.Owner.Id, setup.Product);
        Guid generation;
        OutboxMessage intent;
        await using (var context = Database.CreateContext())
        {
            generation = (await context.Set<Product>().SingleAsync(value => value.Id == deleted.Id)).DeletionGeneration!.Value;
            intent = await context.Set<OutboxMessage>().AsNoTracking().SingleAsync(value => value.Kind == ProductDeletionScheduleHandler.KindName);
            Assert.DoesNotContain(deleted.Id.ToString(), intent.ProtectedPayload);
        }

        await PumpAsync();
        await PumpAsync();
        string jobId;
        await using (var context = Database.CreateContext())
        {
            var product = await context.Set<Product>().SingleAsync(value => value.Id == deleted.Id);
            jobId = product.ScheduledPurgeJobId!;
            Assert.NotNull(jobId);
            Assert.Equal(deleted.LastUpdatedAt, product.LastUpdatedAt);
            Assert.NotEqual(deleted.RowVersion, Convert.ToBase64String(product.RowVersion));
        }

        await using (var scope = Factory.Services.CreateAsyncScope())
        {
            var handler = scope.ServiceProvider.GetServices<HawalekNow.Application.Shared.Messaging.IOutboxHandler>().Single(value => value.Kind == ProductDeletionScheduleHandler.KindName);
            Assert.Equal(HawalekNow.Application.Shared.Messaging.OutboxHandlingResult.Completed, await handler.HandleAsync(intent.Id, intent.ProtectedPayload, default));
        }

        var storage = Factory.Services.GetRequiredService<JobStorage>();
        using (var connection = storage.GetConnection())
        {
            var stored = connection.GetJobData(jobId);
            Assert.Equal("Scheduled", stored.State);
            Assert.Equal(typeof(ProductPurgeJob), stored.Job.Type);
            Assert.Equal(deleted.Id, Assert.IsType<Guid>(stored.Job.Args[0]));
            Assert.Equal(generation, Assert.IsType<Guid>(stored.Job.Args[1]));
            Assert.Equal(3, stored.Job.Args.Count);
        }

        await using (var context = Database.CreateContext())
        {
            Assert.Equal(1, await context.Database.SqlQueryRaw<int>("SELECT COUNT(*) AS [Value] FROM [hangfire].[Job]").SingleAsync());
            var args = await context.Database.SqlQueryRaw<string>("SELECT [Arguments] AS [Value] FROM [hangfire].[Job]").ToArrayAsync();
            Assert.All(args, value =>
            {
                Assert.DoesNotContain(setup.Seed.Owner.Email, value);
                Assert.DoesNotContain(setup.Seed.Owner.Password, value);
                Assert.DoesNotContain(Root, value);
            });
        }

        Clock.Advance(TimeSpan.FromDays(30));
        await RestartAsync(background: true);
        var jobs = Factory.Services.GetRequiredService<IBackgroundJobClient>();
        Assert.True(jobs.ChangeState(jobId, new EnqueuedState("storage"), "Scheduled"));
        var duplicate = jobs.Enqueue<ProductPurgeJob>(job => job.RunAsync(deleted.Id, generation, CancellationToken.None));
        storage = Factory.Services.GetRequiredService<JobStorage>();
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(45));
        while (true)
        {
            using var connection = storage.GetConnection();
            if (connection.GetJobData(jobId)?.State == "Succeeded" && connection.GetJobData(duplicate)?.State == "Succeeded")
                break;
            await Task.Delay(100, timeout.Token);
        }

        await PumpAsync();
        await using var verify = Database.CreateContext();
        Assert.False(await verify.Set<Product>().AnyAsync(value => value.Id == deleted.Id));
        Assert.Single(await verify.Set<AuditEntry>().Where(value => value.TargetId == deleted.Id && value.Operation == "Product.Purge").ToArrayAsync());
        Assert.Equal(2, await verify.Set<OutboxMessage>().CountAsync(value => value.Kind == StoredImageDeleteHandler.KindName));
        Assert.Empty(Directory.EnumerateFiles(Root, "*.png"));
    }

    [Fact]
    public async Task Deadline_rejects_restore_and_purge_defers_file_removal_until_committed_intents_then_repeats_harmlessly()
    {
        var setup = await SetupAsync();
        var deleted = await DeleteAsync(setup.Seed.Owner.Id, setup.Product);
        ProductImage image;
        Guid generation;
        await using (var context = Database.CreateContext())
        {
            image = await context.Set<ProductImage>().SingleAsync(value => value.ProductId == deleted.Id);
            generation = (await context.Set<Product>().SingleAsync(value => value.Id == deleted.Id)).DeletionGeneration!.Value;
        }

        await PurgeAsync(deleted.Id, generation);
        Assert.NotNull(await Files.ReadImageAsync(image.DisplayKey, default));
        Clock.Advance(TimeSpan.FromDays(30));
        Assert.Equal(ErrorKind.Conflict, (await RestoreAsync(setup.Seed.Owner.Id, deleted)).Error?.Kind);
        await PurgeAsync(deleted.Id, generation);
        await PurgeAsync(deleted.Id, generation);
        Assert.NotNull(await Files.ReadImageAsync(image.DisplayKey, default));
        Assert.NotNull(await Files.ReadImageAsync(image.ThumbnailKey, default));
        await using (var context = Database.CreateContext())
        {
            Assert.False(await context.Set<Product>().AnyAsync(value => value.Id == deleted.Id));
            Assert.False(await context.Set<ProductImage>().AnyAsync(value => value.ProductId == deleted.Id));
            Assert.False(await context.Set<ProductListing>().AnyAsync(value => value.ProductId == deleted.Id));
            Assert.Single(await context.Set<AuditEntry>().Where(value => value.TargetId == deleted.Id && value.Operation == "Product.Purge").ToArrayAsync());
            Assert.Equal(2, await context.Set<OutboxMessage>().CountAsync(value => value.Kind == StoredImageDeleteHandler.KindName && value.State == OutboxState.Pending));
        }

        await PumpAsync();
        await PumpAsync();
        Assert.Null(await Files.ReadImageAsync(image.DisplayKey, default));
        Assert.Null(await Files.ReadImageAsync(image.ThumbnailKey, default));
    }

    [Fact]
    public async Task Old_generation_cannot_delete_restored_new_images_or_a_later_deletion_generation()
    {
        var setup = await SetupAsync();
        var deleted = await DeleteAsync(setup.Seed.Owner.Id, setup.Product);
        Guid old;
        await using (var context = Database.CreateContext())
            old = (await context.Set<Product>().SingleAsync(value => value.Id == deleted.Id)).DeletionGeneration!.Value;
        Clock.Advance(TimeSpan.FromDays(1));
        var restored = (await RestoreAsync(setup.Seed.Owner.Id, deleted)).Value;
        await using (var context = Database.CreateContext())
        {
            restored = (await ProductImageTestData.Service(Database, context, Files, Clock).UploadAsync(setup.Seed.Owner.Id, restored.Id, restored.RowVersion, new MemoryStream(StorageTestImages.Png(4, 3)), default)).Value;
        }

        Clock.Advance(TimeSpan.FromDays(29));
        await PurgeAsync(restored.Id, old);
        await using (var context = Database.CreateContext())
            Assert.Equal(2, await context.Set<ProductImage>().CountAsync(value => value.ProductId == restored.Id));
        var redeleted = await DeleteAsync(setup.Seed.Owner.Id, restored);
        Guid current;
        await using (var context = Database.CreateContext())
            current = (await context.Set<Product>().SingleAsync(value => value.Id == redeleted.Id)).DeletionGeneration!.Value;
        Assert.NotEqual(old, current);
        await PurgeAsync(redeleted.Id, old);
        await using (var context = Database.CreateContext())
        {
            var images = await context.Set<ProductImage>().Where(value => value.ProductId == redeleted.Id).ToArrayAsync();
            Assert.Equal(2, images.Length);
            foreach (var image in images)
            {
                Assert.NotNull(await Files.ReadImageAsync(image.DisplayKey, default));
                Assert.NotNull(await Files.ReadImageAsync(image.ThumbnailKey, default));
            }

            Assert.False(await context.Set<AuditEntry>().AnyAsync(value => value.TargetId == redeleted.Id && value.Operation == "Product.Purge"));
            Assert.False(await context.Set<OutboxMessage>().AnyAsync(value => value.Kind == StoredImageDeleteHandler.KindName));
        }

        await PumpAsync();
        redeleted = await OwnAsync(setup.Seed.Owner.Id, redeleted.Id); // scheduling may update aggregate RowVersion
        Assert.True((await RestoreAsync(setup.Seed.Owner.Id, redeleted)).IsSuccess);
        Clock.Advance(TimeSpan.FromDays(30));
        await PurgeAsync(redeleted.Id, current);
        await using var verify = Database.CreateContext();
        Assert.True(await verify.Set<Product>().AnyAsync(value => value.Id == redeleted.Id && value.DeletedAt == null));
    }

    [Fact]
    public async Task Purge_deletion_intent_cannot_delete_a_variant_still_referenced_by_another_products_opposite_column()
    {
        var first = await SetupAsync();
        var other = await SetupAsync(published: false, images: 0);
        ProductImage source;
        await using (var context = Database.CreateContext())
        {
            source = await context.Set<ProductImage>().AsNoTracking().SingleAsync(value => value.ProductId == first.Product.Id);
            var product = await context.Set<Product>().Include(value => value.Images).SingleAsync(value => value.Id == other.Product.Id);
            var image = product.AddImage(new(source.ThumbnailKey, source.ThumbnailWidth, source.ThumbnailHeight, source.ThumbnailLength), new(Guid.NewGuid().ToString("N"), 1, 1, 8), Clock.GetUtcNow());
            context.Add(image);
            await context.SaveChangesAsync();
        }

        var deleted = await DeleteAsync(first.Seed.Owner.Id, first.Product);
        Guid generation;
        await using (var context = Database.CreateContext())
            generation = (await context.Set<Product>().SingleAsync(value => value.Id == deleted.Id)).DeletionGeneration!.Value;
        Clock.Advance(TimeSpan.FromDays(30));
        await PurgeAsync(deleted.Id, generation);
        await PumpAsync();
        Assert.Null(await Files.ReadImageAsync(source.DisplayKey, default));
        Assert.NotNull(await Files.ReadImageAsync(source.ThumbnailKey, default));
        await using (var context = Database.CreateContext())
        {
            Assert.True(await context.Set<ProductImage>().AnyAsync(value => value.ProductId == other.Product.Id && value.DisplayKey == source.ThumbnailKey));
            Assert.Single(await context.Set<OutboxMessage>().Where(value => value.Kind == StoredImageDeleteHandler.KindName && value.State == OutboxState.Suppressed).ToArrayAsync());
            await context.Set<ProductImage>().Where(value => value.ProductId == other.Product.Id).ExecuteDeleteAsync();
            Assert.Equal(1, await new LogoReconciliationJob(Files, StoreTestData.LogoCleanup(context, Files), Clock).RunAsync(default));
        }

        Assert.Null(await Files.ReadImageAsync(source.ThumbnailKey, default));
    }
}
