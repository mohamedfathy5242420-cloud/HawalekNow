using System.Data.Common;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Shared.Auditing;
using HawalekNow.Infrastructure.Modules.Identity;
using HawalekNow.Infrastructure.Shared.Messaging;
using HawalekNow.Infrastructure.Shared.Persistence;
using HawalekNow.Infrastructure.Shared.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace HawalekNow.IntegrationTests;

public sealed class ProductTrashConcurrencyTests : ProductTrashFixture
{
    private HawalekDbContext Context(IInterceptor interceptor) => new(new DbContextOptionsBuilder<HawalekDbContext>()
        .UseSqlServer(Database.ConnectionString, sql => sql.UseNetTopologySuite()).AddInterceptors(interceptor).Options);

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Failure_after_saved_delete_or_restore_rolls_back_product_audit_and_schedule_intent(bool restoring)
    {
        var setup = await SetupAsync(); var original = setup.Product;
        if (restoring) original = await DeleteAsync(setup.Seed.Owner.Id, original);
        var operation = restoring ? "Product.Restore" : "Product.Delete"; var failure = new FailAfterLifecycleSave(original.Id, operation);
        int intents; await using (var before = Database.CreateContext()) intents = await before.Set<OutboxMessage>().CountAsync();
        await using (var context = Context(failure))
        {
            var result = restoring ? await Lifecycle(context).RestoreAsync(setup.Seed.Owner.Id, original.Id, original.RowVersion, default) :
                await Lifecycle(context).DeleteAsync(setup.Seed.Owner.Id, original.Id, original.RowVersion, default);
            Assert.Equal(ErrorKind.Conflict, result.Error?.Kind);
        }
        Assert.True(failure.SawPersistedChanges);
        await using var read = Database.CreateContext(); var product = await read.Set<Product>().Include(value => value.Images).SingleAsync(value => value.Id == original.Id);
        Assert.Equal(original.DeletedAt, product.DeletedAt); Assert.Equal(original.PurgeAt, product.PurgeAt); Assert.Equal(original.RowVersion, Convert.ToBase64String(product.RowVersion));
        Assert.Equal(intents, await read.Set<OutboxMessage>().CountAsync()); Assert.False(await read.Set<AuditEntry>().AnyAsync(value => value.TargetId == original.Id && value.Operation == operation));
        foreach (var image in product.Images) { Assert.NotNull(await Files.ReadImageAsync(image.DisplayKey, default)); Assert.NotNull(await Files.ReadImageAsync(image.ThumbnailKey, default)); }
    }

    [Fact]
    public async Task Failed_purge_after_real_SQL_deletes_rolls_back_metadata_file_intents_and_audit_then_retry_succeeds()
    {
        var setup = await SetupAsync(); var deleted = await DeleteAsync(setup.Seed.Owner.Id, setup.Product); Guid generation;
        await using (var context = Database.CreateContext()) generation = (await context.Set<Product>().SingleAsync(value => value.Id == deleted.Id)).DeletionGeneration!.Value;
        Clock.Advance(TimeSpan.FromDays(30)); var failure = new FailAfterPurgeSave(deleted.Id);
        await using (var context = Context(failure))
        { var error = await Assert.ThrowsAsync<InvalidOperationException>(() => PurgeJob(context).RunAsync(deleted.Id, generation, default)); Assert.Equal("Product purge failed.", error.Message); Assert.Null(error.InnerException); }
        Assert.True(failure.SawDeletedMetadataAndIntents);
        await using (var context = Database.CreateContext())
        {
            var product = await context.Set<Product>().Include(value => value.Images).SingleAsync(value => value.Id == deleted.Id); Assert.Equal(generation, product.DeletionGeneration);
            Assert.Equal(deleted.RowVersion, Convert.ToBase64String(product.RowVersion)); Assert.Single(product.Images);
            Assert.False(await context.Set<AuditEntry>().AnyAsync(value => value.TargetId == deleted.Id && value.Operation == "Product.Purge"));
            Assert.False(await context.Set<OutboxMessage>().AnyAsync(value => value.Kind == StoredImageDeleteHandler.KindName));
            foreach (var image in product.Images) { Assert.NotNull(await Files.ReadImageAsync(image.DisplayKey, default)); Assert.NotNull(await Files.ReadImageAsync(image.ThumbnailKey, default)); }
        }
        await PurgeAsync(deleted.Id, generation); await PumpAsync(); await PumpAsync();
        await using var read = Database.CreateContext(); Assert.False(await read.Set<Product>().AnyAsync(value => value.Id == deleted.Id)); Assert.Empty(Directory.EnumerateFiles(Root, "*.png"));
    }

    [Fact]
    public async Task Lost_real_purge_commit_acknowledgement_retries_without_duplicate_audit_or_deletion_intents()
    {
        var setup = await SetupAsync(); var deleted = await DeleteAsync(setup.Seed.Owner.Id, setup.Product); Guid generation;
        await using (var context = Database.CreateContext()) generation = (await context.Set<Product>().SingleAsync(value => value.Id == deleted.Id)).DeletionGeneration!.Value;
        Clock.Advance(TimeSpan.FromDays(30));
        await using (var context = Context(new FailAfterCommit())) await Assert.ThrowsAsync<InvalidOperationException>(() => PurgeJob(context).RunAsync(deleted.Id, generation, default));
        await PurgeAsync(deleted.Id, generation);
        await using (var context = Database.CreateContext())
        {
            Assert.False(await context.Set<Product>().AnyAsync(value => value.Id == deleted.Id));
            Assert.Single(await context.Set<AuditEntry>().Where(value => value.TargetId == deleted.Id && value.Operation == "Product.Purge").ToArrayAsync());
            Assert.Equal(2, await context.Set<OutboxMessage>().CountAsync(value => value.Kind == StoredImageDeleteHandler.KindName));
        }
        Assert.Equal(2, Directory.EnumerateFiles(Root, "*.png").Count()); await PumpAsync(); Assert.Empty(Directory.EnumerateFiles(Root, "*.png"));
    }

    [Fact]
    public async Task Restore_committed_while_old_job_waits_on_real_SQL_cannot_lose_its_images()
    {
        var setup = await SetupAsync(); var deleted = await DeleteAsync(setup.Seed.Owner.Id, setup.Product); Guid generation;
        await using (var context = Database.CreateContext()) generation = (await context.Set<Product>().SingleAsync(value => value.Id == deleted.Id)).DeletionGeneration!.Value;
        Clock.Advance(TimeSpan.FromDays(30) - TimeSpan.FromMinutes(1)); var gate = new HoldAfterRestoreSave(deleted.Id);
        await using var restoreContext = Context(gate);
        var restore = Lifecycle(restoreContext).RestoreAsync(setup.Seed.Owner.Id, deleted.Id, deleted.RowVersion, default);
        try
        {
            await gate.Saved.Task.WaitAsync(TimeSpan.FromSeconds(10)); Clock.Advance(TimeSpan.FromMinutes(1));
            var purge = PurgeAsync(deleted.Id, generation); await Task.Delay(100); Assert.False(purge.IsCompleted);
            gate.Release.TrySetResult(); Assert.True((await restore).IsSuccess); await purge;
        }
        finally { gate.Release.TrySetResult(); }
        await using var read = Database.CreateContext(); var product = await read.Set<Product>().Include(value => value.Images).SingleAsync(value => value.Id == deleted.Id);
        Assert.Null(product.DeletedAt); Assert.Single(product.Images); Assert.False(await read.Set<AuditEntry>().AnyAsync(value => value.TargetId == deleted.Id && value.Operation == "Product.Purge"));
        Assert.False(await read.Set<OutboxMessage>().AnyAsync(value => value.Kind == StoredImageDeleteHandler.KindName));
        foreach (var image in product.Images) { Assert.NotNull(await Files.ReadImageAsync(image.DisplayKey, default)); Assert.NotNull(await Files.ReadImageAsync(image.ThumbnailKey, default)); }
    }

    [Fact]
    public async Task Restore_and_purge_recheck_deadline_after_waiting_for_Identity_owner_state_lock()
    {
        var setup = await SetupAsync(); var deleted = await DeleteAsync(setup.Seed.Owner.Id, setup.Product); Guid generation;
        await using (var context = Database.CreateContext()) generation = (await context.Set<Product>().SingleAsync(value => value.Id == deleted.Id)).DeletionGeneration!.Value;
        Clock.Advance(TimeSpan.FromDays(30) - TimeSpan.FromMinutes(1));
        await using var locked = Database.CreateContext(); await using var transaction = await locked.BeginAsync(); await new IdentityStateLock(locked).AcquireAsync(setup.Seed.Owner.Id, default);
        var restore = RestoreAsync(setup.Seed.Owner.Id, deleted); var purge = PurgeAsync(deleted.Id, generation);
        await Task.Delay(100); Assert.False(restore.IsCompleted); Assert.False(purge.IsCompleted);
        Clock.Advance(TimeSpan.FromMinutes(1)); await transaction.CommitAsync();
        Assert.True((await restore).Error?.Kind is ErrorKind.Conflict or ErrorKind.NotFound); await purge;
        await using var read = Database.CreateContext(); Assert.False(await read.Set<Product>().AnyAsync(value => value.Id == deleted.Id));
        Assert.False(await read.Set<AuditEntry>().AnyAsync(value => value.TargetId == deleted.Id && value.Operation == "Product.Restore"));
    }

    private sealed class FailAfterLifecycleSave(Guid id, string operation) : SaveChangesInterceptor
    {
        public bool SawPersistedChanges { get; private set; }
        public override async ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
        {
            var context = (HawalekDbContext)eventData.Context!;
            SawPersistedChanges = context.Database.CurrentTransaction is not null &&
                await context.Set<AuditEntry>().AnyAsync(value => value.TargetId == id && value.Operation == operation, cancellationToken) &&
                await context.Set<Product>().AnyAsync(value => value.Id == id && (operation == "Product.Delete" ? value.DeletedAt != null : value.DeletedAt == null), cancellationToken);
            throw new DbUpdateException("Test-only failure after persisted lifecycle and audit.");
        }
    }
    private sealed class FailAfterPurgeSave(Guid id) : SaveChangesInterceptor
    {
        public bool SawDeletedMetadataAndIntents { get; private set; }
        public override async ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
        {
            var context = (HawalekDbContext)eventData.Context!;
            SawDeletedMetadataAndIntents = context.Database.CurrentTransaction is not null && !await context.Set<Product>().AnyAsync(value => value.Id == id, cancellationToken) &&
                await context.Set<AuditEntry>().AnyAsync(value => value.TargetId == id && value.Operation == "Product.Purge", cancellationToken) &&
                await context.Set<OutboxMessage>().CountAsync(value => value.Kind == StoredImageDeleteHandler.KindName, cancellationToken) == 2;
            throw new DbUpdateException("Test-only failure after real product purge SQL.");
        }
    }
    private sealed class FailAfterCommit : DbTransactionInterceptor
    {
        private bool armed = true;
        public override Task TransactionCommittedAsync(DbTransaction transaction, TransactionEndEventData eventData, CancellationToken cancellationToken = default)
        { if (armed) { armed = false; throw new IOException("Test-only lost purge acknowledgement."); } return Task.CompletedTask; }
    }
    private sealed class HoldAfterRestoreSave(Guid id) : SaveChangesInterceptor
    {
        public TaskCompletionSource Saved { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public TaskCompletionSource Release { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public override async ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
        {
            var context = (HawalekDbContext)eventData.Context!;
            Assert.True(await context.Set<Product>().AnyAsync(value => value.Id == id && value.DeletedAt == null, cancellationToken));
            Assert.True(await context.Set<AuditEntry>().AnyAsync(value => value.TargetId == id && value.Operation == "Product.Restore", cancellationToken));
            Saved.TrySetResult(); await Release.Task.WaitAsync(TimeSpan.FromSeconds(10), cancellationToken); return result;
        }
    }
}
