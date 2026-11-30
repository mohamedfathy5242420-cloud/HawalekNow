using System.Data.Common;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Application.Shared.Storage;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Modules.Identity;
using HawalekNow.Domain.Modules.Merchants;
using HawalekNow.Domain.Shared.Auditing;
using HawalekNow.Infrastructure.Modules.Merchants;
using HawalekNow.Infrastructure.Shared.Messaging;
using HawalekNow.Infrastructure.Shared.Persistence;
using HawalekNow.Infrastructure.Shared.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.IntegrationTests;

public sealed class ProductImagePersistenceTests(SqlDatabase database) : IClassFixture<SqlDatabase>, IAsyncLifetime
{
    private readonly string root = StoreTestData.Root();
    private IdentityApiFactory factory = null!;
    private LocalFileStorage files = null!;
    public Task InitializeAsync()
    {
        files = new(root, TimeProvider.System); factory = new(database, settings: new Dictionary<string, string?> { ["FileStorage:Root"] = root });
        _ = factory.Services; return Task.CompletedTask;
    }
    public Task DisposeAsync() => factory.DisposeAsync().AsTask();
    private HawalekDbContext Context(IInterceptor interceptor) => new(new DbContextOptionsBuilder<HawalekDbContext>()
        .UseSqlServer(database.ConnectionString, sql => sql.UseNetTopologySuite()).AddInterceptors(interceptor).Options);

    [Fact]
    public async Task Second_variant_filesystem_failure_compensates_the_new_display_and_preserves_foreign_collision_contents()
    {
        var setup = await ProductPublicationTestData.CreateAsync(database, factory, images: 0);
        var failing = new StorageFault(files, root, true);
        await using (var context = database.CreateContext())
        {
            Assert.Equal(ErrorKind.Unavailable, (await ProductImageTestData.Service(database, context, failing).UploadAsync(setup.Owner.Id, setup.Product.Id,
                ProductPublicationTestData.Version(setup.Product), new MemoryStream(StorageTestImages.Png()), default)).Error?.Kind);
        }
        Assert.NotNull(failing.DisplayKey); Assert.NotNull(failing.ThumbnailKey);
        Assert.Null(await files.ReadImageAsync(failing.DisplayKey, default));
        Assert.Equal("foreign-keep", await File.ReadAllTextAsync(Path.Combine(root, failing.ThumbnailKey + ".png", "keep.txt")));
        await using var read = database.CreateContext(); Assert.False(await read.Set<ProductImage>().AnyAsync(value => value.ProductId == setup.Product.Id));
        Assert.False(await read.Set<AuditEntry>().AnyAsync(value => value.TargetId == setup.Product.Id && value.Operation == "Product.Image.Add"));
    }

    [Fact]
    public async Task Uncertain_reference_query_retains_file_for_retry_and_public_read_revalidates_eligibility_after_file_IO()
    {
        var setup = await ProductPublicationTestData.CreateAsync(database, factory, images: 0);
        var orphan = Guid.NewGuid().ToString("N"); await files.WriteImageAsync(orphan, new MemoryStream(StorageTestImages.Png()), default);
        await using (var context = database.CreateContext())
        {
            var failing = new FailingReferences();
            await new StoredImageCleanup(context, files, new StoredFileLock(context), [failing]).TryCompensateAsync(orphan);
            Assert.Equal(1, failing.Calls); Assert.NotNull(await files.ReadImageAsync(orphan, default));
            Assert.True(await StoreTestData.ImageCleanup(context, files).DeleteUnreferencedAsync(orphan, default));
        }
        await using (var context = database.CreateContext())
        {
            var product = (await ProductImageTestData.Service(database, context, files).UploadAsync(setup.Owner.Id, setup.Product.Id,
                ProductPublicationTestData.Version(setup.Product), new MemoryStream(StorageTestImages.Png()), default)).Value;
            Assert.True((await ProductPublicationTestData.Service(context).PublishAsync(setup.Owner.Id, setup.Product.Id, product.RowVersion, default)).IsSuccess);
            var wrapped = new StorageFault(files, root, false, async () =>
            {
                await using var change = database.CreateContext(); var store = await change.Set<Store>().SingleAsync(value => value.Id == setup.Store.Id);
                Assert.True(store.TryModerate(StoreModerationAction.Hide, "concurrent visibility change")); await change.SaveChangesAsync();
            });
            Assert.Equal(ErrorKind.NotFound, (await ProductImageTestData.Service(database, context, wrapped).ReadAsync(null, product.Id, product.Images[0].Id, "display", default)).Error?.Kind);
        }
    }

    [Fact]
    public async Task Failure_after_real_SQL_save_rolls_back_image_metadata_and_audit_and_compensates_both_files()
    {
        var setup = await ProductPublicationTestData.CreateAsync(database, factory, images: 0); var failure = new FailAfterImageSaved();
        await using (var context = Context(failure))
        {
            var result = await ProductImageTestData.Service(database, context, files).UploadAsync(setup.Owner.Id, setup.Product.Id,
                ProductPublicationTestData.Version(setup.Product), new MemoryStream(StorageTestImages.Png()), default);
            Assert.Equal(ErrorKind.Unavailable, result.Error?.Kind);
        }
        Assert.True(failure.SawMetadataAndAudit); Assert.NotNull(failure.Image);
        await using var verify = database.CreateContext();
        Assert.False(await verify.Set<ProductImage>().AnyAsync(value => value.ProductId == setup.Product.Id));
        Assert.False(await verify.Set<AuditEntry>().AnyAsync(value => value.TargetId == setup.Product.Id && value.Operation == "Product.Image.Add"));
        Assert.Equal(setup.Product.RowVersion, (await verify.Set<Product>().SingleAsync(value => value.Id == setup.Product.Id)).RowVersion);
        Assert.Null(await files.ReadImageAsync(failure.Image.DisplayKey, default)); Assert.Null(await files.ReadImageAsync(failure.Image.ThumbnailKey, default));
    }

    [Fact]
    public async Task Lost_commit_acknowledgement_keeps_both_committed_references_and_files()
    {
        var setup = await ProductPublicationTestData.CreateAsync(database, factory, images: 0);
        await using (var context = Context(new FailAfterCommit()))
        {
            var result = await ProductImageTestData.Service(database, context, files).UploadAsync(setup.Owner.Id, setup.Product.Id,
                ProductPublicationTestData.Version(setup.Product), new MemoryStream(StorageTestImages.Png(3, 2)), default);
            Assert.Equal(ErrorKind.Unavailable, result.Error?.Kind);
        }
        await using var read = database.CreateContext(); var image = await read.Set<ProductImage>().SingleAsync(value => value.ProductId == setup.Product.Id);
        Assert.NotNull(await new LocalFileStorage(root, TimeProvider.System).ReadImageAsync(image.DisplayKey, default));
        Assert.NotNull(await files.ReadImageAsync(image.ThumbnailKey, default));
        Assert.Single(await read.Set<AuditEntry>().Where(value => value.TargetId == setup.Product.Id && value.Operation == "Product.Image.Add").ToArrayAsync());
        Assert.NotEqual(setup.Product.RowVersion, (await read.Set<Product>().SingleAsync(value => value.Id == setup.Product.Id)).RowVersion);
    }

    [Fact]
    public async Task Frozen_clock_concurrent_uploads_with_same_version_commit_one_pair_and_one_audit()
    {
        var setup = await ProductPublicationTestData.CreateAsync(database, factory, images: 0); var clock = new ManualTimeProvider(DateTimeOffset.UtcNow);
        await using var first = database.CreateContext(); await using var second = database.CreateContext();
        var version = ProductPublicationTestData.Version(setup.Product);
        var results = await Task.WhenAll(ProductImageTestData.Service(database, first, files, clock).UploadAsync(setup.Owner.Id, setup.Product.Id, version, new MemoryStream(StorageTestImages.Png()), default),
            ProductImageTestData.Service(database, second, files, clock).UploadAsync(setup.Owner.Id, setup.Product.Id, version, new MemoryStream(StorageTestImages.Png()), default));
        var winner = Assert.Single(results, value => value.IsSuccess).Value; Assert.Single(results, value => value.Error?.Kind == ErrorKind.Conflict);
        Assert.NotEqual(version, winner.RowVersion); Assert.Equal(clock.GetUtcNow(), winner.LastUpdatedAt);
        await using var read = database.CreateContext(); var image = Assert.Single(await read.Set<ProductImage>().Where(value => value.ProductId == setup.Product.Id).ToArrayAsync());
        Assert.NotNull(await files.ReadImageAsync(image.DisplayKey, default)); Assert.NotNull(await files.ReadImageAsync(image.ThumbnailKey, default));
        Assert.Single(await read.Set<AuditEntry>().Where(value => value.TargetId == setup.Product.Id && value.Operation == "Product.Image.Add").ToArrayAsync());
    }

    [Fact]
    public async Task Primary_switch_and_primary_removal_roll_back_ordered_SQL_changes_audit_and_intents_together()
    {
        var setup = await ProductPublicationTestData.CreateAsync(database, factory, images: 2); var original = setup.Product.Images.Single(value => value.IsPrimary);
        var other = setup.Product.Images.Single(value => !value.IsPrimary); var version = ProductPublicationTestData.Version(setup.Product);
        await using (var context = Context(new FailAfterImageMutation("Product.Image.Primary")))
        {
            Assert.Equal(ErrorKind.Conflict, (await ProductImageTestData.Service(database, context, files).SelectPrimaryAsync(setup.Owner.Id, setup.Product.Id, other.Id, version, default)).Error?.Kind);
        }
        await using (var context = Context(new FailAfterImageMutation("Product.Image.Remove")))
        {
            Assert.Equal(ErrorKind.Conflict, (await ProductImageTestData.Service(database, context, files).RemoveAsync(setup.Owner.Id, setup.Product.Id, original.Id, version, default)).Error?.Kind);
        }
        await using var read = database.CreateContext(); var images = await read.Set<ProductImage>().Where(value => value.ProductId == setup.Product.Id).ToArrayAsync();
        Assert.Equal(2, images.Length); Assert.Equal(original.Id, Assert.Single(images, value => value.IsPrimary).Id);
        Assert.False(await read.Set<AuditEntry>().AnyAsync(value => value.TargetId == setup.Product.Id && value.Operation.StartsWith("Product.Image.")));
        Assert.False(await read.Set<OutboxMessage>().AnyAsync(value => value.Kind == StoredImageDeleteHandler.KindName && value.SubjectId == setup.Owner.Id));
        Assert.Equal(version, Convert.ToBase64String((await read.Set<Product>().SingleAsync(value => value.Id == setup.Product.Id)).RowVersion));
    }

    [Fact]
    public async Task Reconciliation_and_legacy_logo_deletion_protect_draft_product_variants_and_cross_column_and_logo_references()
    {
        var clock = new ManualTimeProvider(DateTimeOffset.UtcNow); var storage = new LocalFileStorage(root, clock);
        var setup = await ProductPublicationTestData.CreateAsync(database, factory, images: 0);
        string display; string thumbnail;
        await using (var context = database.CreateContext())
        {
            Assert.True((await ProductImageTestData.Service(database, context, storage, clock).UploadAsync(setup.Owner.Id, setup.Product.Id,
                ProductPublicationTestData.Version(setup.Product), new MemoryStream(StorageTestImages.Png()), default)).IsSuccess);
            var saved = await context.Set<ProductImage>().SingleAsync(value => value.ProductId == setup.Product.Id); display = saved.DisplayKey; thumbnail = saved.ThumbnailKey;
            var store = await context.Set<Store>().SingleAsync(value => value.Id == setup.Store.Id); store.SetLogo(display);
            Assert.True(ProductText.TryCreate("shared reference", "details", null, out var text)); var second = Product.Create(store.Id, text!, null, clock.GetUtcNow());
            second.AddImage(new(thumbnail, 1, 1, 8), ProductPublicationTestData.Variant(), clock.GetUtcNow()); context.Add(second); await context.SaveChangesAsync();
        }
        var orphan = Guid.NewGuid().ToString("N"); await storage.WriteImageAsync(orphan, new MemoryStream(StorageTestImages.Png()), default); clock.Advance(TimeSpan.FromHours(25));
        await using (var context = database.CreateContext())
        {
            var cleanup = StoreTestData.LogoCleanup(context, storage);
            Assert.False(await cleanup.DeleteUnreferencedAsync(display, default)); Assert.False(await cleanup.DeleteUnreferencedAsync(thumbnail, default));
            Assert.Equal(1, await new LogoReconciliationJob(storage, cleanup, clock).RunAsync(default));
            await context.Set<ProductImage>().Where(value => value.ProductId == setup.Product.Id).ExecuteDeleteAsync();
            Assert.False(await cleanup.DeleteUnreferencedAsync(display, default)); Assert.False(await cleanup.DeleteUnreferencedAsync(thumbnail, default));
            (await context.Set<Store>().SingleAsync(value => value.Id == setup.Store.Id)).SetLogo(null); await context.SaveChangesAsync();
            Assert.True(await cleanup.DeleteUnreferencedAsync(display, default)); Assert.False(await cleanup.DeleteUnreferencedAsync(thumbnail, default));
        }
        Assert.Null(await storage.ReadImageAsync(orphan, default)); Assert.Null(await storage.ReadImageAsync(display, default)); Assert.NotNull(await storage.ReadImageAsync(thumbnail, default));
    }

    [Fact]
    public async Task Committed_photo_deletion_intents_retry_integrity_failure_and_complete_idempotently_after_reference_removal()
    {
        var setup = await ProductPublicationTestData.CreateAsync(database, factory, images: 0); Guid imageId; string display; string thumbnail; string version;
        await using (var context = database.CreateContext())
        {
            var result = await ProductImageTestData.Service(database, context, files).UploadAsync(setup.Owner.Id, setup.Product.Id,
                ProductPublicationTestData.Version(setup.Product), new MemoryStream(StorageTestImages.Png()), default); Assert.True(result.IsSuccess);
            var image = await context.Set<ProductImage>().SingleAsync(value => value.ProductId == setup.Product.Id);
            imageId = image.Id; display = image.DisplayKey; thumbnail = image.ThumbnailKey; version = result.Value.RowVersion;
            Assert.True((await ProductImageTestData.Service(database, context, files).RemoveAsync(setup.Owner.Id, setup.Product.Id, imageId, version, default)).IsSuccess);
        }
        Assert.NotNull(await files.ReadImageAsync(display, default)); Assert.NotNull(await files.ReadImageAsync(thumbnail, default));
        var path = Path.Combine(root, display + ".png"); var original = await File.ReadAllBytesAsync(path); await File.WriteAllTextAsync(path, "changed-retain");
        await using (var scope = factory.Services.CreateAsyncScope()) await scope.ServiceProvider.GetRequiredService<OutboxPump>().RunAsync(default);
        await using (var read = database.CreateContext())
        {
            var intents = await read.Set<OutboxMessage>().Where(value => value.Kind == StoredImageDeleteHandler.KindName && value.SubjectId == setup.Owner.Id).ToArrayAsync();
            Assert.Equal(2, intents.Length); Assert.Single(intents, value => value.State == OutboxState.Pending && value.Attempts == 1);
            Assert.Single(intents, value => value.State == OutboxState.Sent); Assert.All(intents, value => Assert.DoesNotContain(display, value.ProtectedPayload));
            await read.Set<OutboxMessage>().Where(value => value.Kind == StoredImageDeleteHandler.KindName && value.SubjectId == setup.Owner.Id && value.State == OutboxState.Pending)
                .ExecuteUpdateAsync(set => set.SetProperty(value => value.NextAttemptAt, DateTimeOffset.UtcNow.AddSeconds(-1)));
        }
        await File.WriteAllBytesAsync(path, original);
        await using (var scope = factory.Services.CreateAsyncScope()) await scope.ServiceProvider.GetRequiredService<OutboxPump>().RunAsync(default);
        await using (var scope = factory.Services.CreateAsyncScope()) await scope.ServiceProvider.GetRequiredService<OutboxPump>().RunAsync(default);
        Assert.Null(await files.ReadImageAsync(display, default)); Assert.Null(await files.ReadImageAsync(thumbnail, default));
        await using var verify = database.CreateContext(); Assert.All(await verify.Set<OutboxMessage>().Where(value => value.Kind == StoredImageDeleteHandler.KindName && value.SubjectId == setup.Owner.Id).ToArrayAsync(), value => Assert.Equal(OutboxState.Sent, value.State));
    }

    private sealed class FailAfterImageSaved : SaveChangesInterceptor
    {
        public ProductImage? Image { get; private set; }
        public bool SawMetadataAndAudit { get; private set; }
        public override async ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
        {
            var context = (HawalekDbContext)eventData.Context!; Image = context.ChangeTracker.Entries<ProductImage>().SingleOrDefault()?.Entity;
            if (Image is null) return result;
            SawMetadataAndAudit = context.Database.CurrentTransaction is not null && await context.Set<ProductImage>().AsNoTracking().AnyAsync(value => value.Id == Image.Id, cancellationToken)
                && await context.Set<AuditEntry>().AnyAsync(value => value.TargetId == Image.ProductId && value.Operation == "Product.Image.Add", cancellationToken);
            throw new IOException("Test-only failure after SQL save.");
        }
    }
    private sealed class FailingReferences : IStoredImageReferences
    {
        public int Calls { get; private set; }
        public Task<bool> ContainsAsync(string key, CancellationToken cancellationToken)
        { Calls++; throw new InvalidOperationException("Test-only unavailable SQL reference decision."); }
    }
    private sealed class StorageFault(IFileStorage inner, string root, bool collide, Func<Task>? afterRead = null) : IFileStorage
    {
        public string? DisplayKey { get; private set; }
        public string? ThumbnailKey { get; private set; }
        public Task<StoredImage> WriteImageAsync(string key, Stream input, CancellationToken cancellationToken) => inner.WriteImageAsync(key, input, cancellationToken);
        public async Task<StoredProductImages> WriteProductImagesAsync(string displayKey, string thumbnailKey, Stream input, CancellationToken cancellationToken)
        {
            DisplayKey = displayKey; ThumbnailKey = thumbnailKey;
            if (collide)
            {
                // Initialize only the owned test root, then force an actual second-variant filesystem collision.
                await inner.DeleteOwnedAsync(Guid.NewGuid().ToString("N"), cancellationToken);
                var directory = Path.Combine(root, thumbnailKey + ".png"); Directory.CreateDirectory(directory);
                await File.WriteAllTextAsync(Path.Combine(directory, "keep.txt"), "foreign-keep", cancellationToken);
            }
            return await inner.WriteProductImagesAsync(displayKey, thumbnailKey, input, cancellationToken);
        }
        public async Task<byte[]?> ReadImageAsync(string key, CancellationToken cancellationToken)
        { var bytes = await inner.ReadImageAsync(key, cancellationToken); if (afterRead is not null) await afterRead(); return bytes; }
        public Task DeleteOwnedAsync(string key, CancellationToken cancellationToken) => inner.DeleteOwnedAsync(key, cancellationToken);
        public IAsyncEnumerable<StoredImage> OldImagesAsync(DateTimeOffset olderThan, CancellationToken cancellationToken) => inner.OldImagesAsync(olderThan, cancellationToken);
    }
    private sealed class FailAfterCommit : DbTransactionInterceptor
    {
        private bool armed = true;
        public override Task TransactionCommittedAsync(DbTransaction transaction, TransactionEndEventData eventData, CancellationToken cancellationToken = default)
        { if (armed) { armed = false; throw new IOException("Test-only lost Commit acknowledgement."); } return Task.CompletedTask; }
    }
    private sealed class FailAfterImageMutation(string operation) : SaveChangesInterceptor
    {
        public override async ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
        {
            var context = (HawalekDbContext)eventData.Context!;
            Assert.True(await context.Set<AuditEntry>().AnyAsync(value => value.Operation == operation, cancellationToken));
            throw new DbUpdateException("Test-only failure after ordered image SQL and audit were saved.");
        }
    }
}
