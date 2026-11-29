using System.Net;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Modules.Merchants;
using HawalekNow.Domain.Shared.Auditing;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace HawalekNow.IntegrationTests;

public sealed class ProductActivityIntegrationTests(SqlDatabase database) : IClassFixture<SqlDatabase>, IAsyncLifetime
{
    private readonly IdentityApiFactory factory = new(database);
    public Task InitializeAsync() { _ = factory.Services; return Task.CompletedTask; }
    public Task DisposeAsync() => factory.DisposeAsync().AsTask();

    [Fact]
    public async Task Pending_and_rejection_preserve_public_products_then_approval_drafts_incompatible_products_with_audit()
    {
        var setup = await ProductPublicationTestData.CreateAsync(database, factory);
        var target = await StoreTestData.ActivityAsync(database);
        await using var context = database.CreateContext(); var products = ProductPublicationTestData.Service(context); var changes = ActivityChangeTestData.Service(context);
        var published = await products.PublishAsync(setup.Owner.Id, setup.Product.Id, ProductPublicationTestData.Version(setup.Product), default); Assert.True(published.IsSuccess);
        var request = (await changes.RequestAsync(setup.Owner.Id, setup.Store.Id, new(target, setup.Store.RowVersion), default)).Value;
        using var guest = factory.CreateHttpsClient();
        using (var response = await guest.GetAsync($"/api/v1/products/{setup.Product.Id}")) Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True((await changes.ReviewAsync(setup.Admin.Id, request.Id, false, new(request.RowVersion, request.StoreRowVersion, "not yet"), default)).IsSuccess);
        using (var response = await guest.GetAsync($"/api/v1/products/{setup.Product.Id}")) Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        request = (await changes.RequestAsync(setup.Owner.Id, setup.Store.Id, new(target, setup.Store.RowVersion), default)).Value;
        Assert.True((await changes.ReviewAsync(setup.Admin.Id, request.Id, true, new(request.RowVersion, request.StoreRowVersion, "new scope"), default)).IsSuccess);
        context.ChangeTracker.Clear(); var product = await context.Set<Product>().Include(value => value.Images).SingleAsync(value => value.Id == setup.Product.Id);
        Assert.Equal(ProductStatus.Draft, product.Status); Assert.Equal(setup.Category.Id, product.CategoryId); Assert.Single(product.Images);
        Assert.NotEqual(published.Value.RowVersion, ProductPublicationTestData.Version(product));
        Assert.Equal(target, (await context.Set<Store>().SingleAsync(value => value.Id == setup.Store.Id)).ActivityId);
        var audit = await context.Set<AuditEntry>().SingleAsync(value => value.TargetId == product.Id && value.Operation == "Product.ActivityChange.Draft");
        Assert.Equal(setup.Admin.Id, audit.ActorId); Assert.Equal("new scope", audit.Reason); Assert.Equal("Published", audit.PreviousState); Assert.Equal("Draft", audit.CurrentState);
        using (var response = await guest.GetAsync($"/api/v1/products/{product.Id}")) Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal(ErrorKind.Validation, (await products.PublishAsync(setup.Owner.Id, product.Id, ProductPublicationTestData.Version(product), default)).Error?.Kind);
    }

    [Fact]
    public async Task Failure_after_saved_store_request_product_and_both_audits_rolls_back_every_change()
    {
        var setup = await ProductPublicationTestData.CreateAsync(database, factory); var target = await StoreTestData.ActivityAsync(database);
        await using var seed = database.CreateContext();
        var published = (await ProductPublicationTestData.Service(seed).PublishAsync(setup.Owner.Id, setup.Product.Id, ProductPublicationTestData.Version(setup.Product), default)).Value;
        var request = (await ActivityChangeTestData.Service(seed).RequestAsync(setup.Owner.Id, setup.Store.Id, new(target, setup.Store.RowVersion), default)).Value;
        var failure = new FailAfterCombinedSave(setup.Store.Id, setup.Product.Id, request.Id, target);
        var options = new DbContextOptionsBuilder<HawalekDbContext>().UseSqlServer(database.ConnectionString, sql => sql.UseNetTopologySuite()).AddInterceptors(failure).Options;
        await using (var context = new HawalekDbContext(options))
            await Assert.ThrowsAsync<IOException>(() => ActivityChangeTestData.Service(context).ReviewAsync(setup.Admin.Id, request.Id, true, new(request.RowVersion, request.StoreRowVersion, "rollback test"), default));
        Assert.True(failure.SawAll);
        await using var read = database.CreateContext();
        Assert.Equal(setup.Store.ActivityId, (await read.Set<Store>().SingleAsync(value => value.Id == setup.Store.Id)).ActivityId);
        Assert.Equal(ActivityChangeStatus.Pending, (await read.Set<StoreActivityChange>().SingleAsync(value => value.Id == request.Id)).Status);
        var product = await read.Set<Product>().SingleAsync(value => value.Id == setup.Product.Id); Assert.Equal(ProductStatus.Published, product.Status); Assert.Equal(published.RowVersion, ProductPublicationTestData.Version(product));
        Assert.False(await read.Set<AuditEntry>().AnyAsync(value => value.TargetId == product.Id && value.Operation == "Product.ActivityChange.Draft"));
        Assert.False(await read.Set<AuditEntry>().AnyAsync(value => value.TargetId == setup.Store.Id && value.Operation == "Store.ActivityChange.Approve"));
    }

    [Fact]
    public async Task Product_rowversion_race_aborts_activity_decision_and_store_change_in_the_outer_transaction()
    {
        var setup = await ProductPublicationTestData.CreateAsync(database, factory); var target = await StoreTestData.ActivityAsync(database);
        await using var seed = database.CreateContext();
        Assert.True((await ProductPublicationTestData.Service(seed).PublishAsync(setup.Owner.Id, setup.Product.Id, ProductPublicationTestData.Version(setup.Product), default)).IsSuccess);
        var request = (await ActivityChangeTestData.Service(seed).RequestAsync(setup.Owner.Id, setup.Store.Id, new(target, setup.Store.RowVersion), default)).Value;
        var race = new ConcurrentProductWrite(database, setup.Product.Id);
        var options = new DbContextOptionsBuilder<HawalekDbContext>().UseSqlServer(database.ConnectionString, sql => sql.UseNetTopologySuite()).AddInterceptors(race).Options;
        await using (var context = new HawalekDbContext(options))
        {
            var result = await ActivityChangeTestData.Service(context).ReviewAsync(setup.Admin.Id, request.Id, true, new(request.RowVersion, request.StoreRowVersion, "raced decision"), default);
            Assert.Equal(ErrorKind.Conflict, result.Error?.Kind);
        }
        Assert.True(race.Wrote);
        await using var read = database.CreateContext(); var product = await read.Set<Product>().SingleAsync(value => value.Id == setup.Product.Id);
        Assert.Equal("concurrent writer", product.Name); Assert.Equal(ProductStatus.Published, product.Status);
        Assert.Equal(setup.Store.ActivityId, (await read.Set<Store>().SingleAsync(value => value.Id == setup.Store.Id)).ActivityId);
        Assert.Equal(ActivityChangeStatus.Pending, (await read.Set<StoreActivityChange>().SingleAsync(value => value.Id == request.Id)).Status);
        Assert.False(await read.Set<AuditEntry>().AnyAsync(value => value.TargetId == product.Id && value.Operation == "Product.ActivityChange.Draft"));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Real_concurrent_publish_or_edit_and_activity_approval_cannot_leave_an_incompatible_public_product(bool publish)
    {
        var setup = await ProductPublicationTestData.CreateAsync(database, factory); var target = await StoreTestData.ActivityAsync(database);
        var version = ProductPublicationTestData.Version(setup.Product);
        await using var seed = database.CreateContext();
        if (!publish) version = (await ProductPublicationTestData.Service(seed).PublishAsync(setup.Owner.Id, setup.Product.Id, version, default)).Value.RowVersion;
        var request = (await ActivityChangeTestData.Service(seed).RequestAsync(setup.Owner.Id, setup.Store.Id, new(target, setup.Store.RowVersion), default)).Value;
        await using var first = database.CreateContext(); await using var second = database.CreateContext(); var products = ProductPublicationTestData.Service(first);
        var mutation = publish ? products.PublishAsync(setup.Owner.Id, setup.Product.Id, version, default) : products.UpdateAsync(setup.Owner.Id, setup.Product.Id, new(version, "concurrent edit", "details", CategoryId: setup.Category.Id), default);
        var approval = ActivityChangeTestData.Service(second).ReviewAsync(setup.Admin.Id, request.Id, true, new(request.RowVersion, request.StoreRowVersion, "new activity"), default);
        await Task.WhenAll(mutation, approval);
        Assert.True((await approval).IsSuccess); var changed = await mutation; Assert.True(changed.IsSuccess || changed.Error?.Kind is ErrorKind.Conflict or ErrorKind.Validation);
        await using var read = database.CreateContext(); Assert.Equal(ProductStatus.Draft, (await read.Set<Product>().SingleAsync(value => value.Id == setup.Product.Id)).Status);
        Assert.Equal(target, (await read.Set<Store>().SingleAsync(value => value.Id == setup.Store.Id)).ActivityId);
        using var guest = factory.CreateHttpsClient(); using var response = await guest.GetAsync($"/api/v1/products/{setup.Product.Id}"); Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private sealed class FailAfterCombinedSave(Guid storeId, Guid productId, Guid requestId, Guid target) : SaveChangesInterceptor
    {
        public bool SawAll { get; private set; }
        public override async ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
        {
            var context = (HawalekDbContext)eventData.Context!;
            if (!await context.Set<StoreActivityChange>().AsNoTracking().AnyAsync(value => value.Id == requestId && value.Status == ActivityChangeStatus.Approved, cancellationToken)) return result;
            SawAll = context.Database.CurrentTransaction is not null && await context.Set<Store>().AsNoTracking().AnyAsync(value => value.Id == storeId && value.ActivityId == target, cancellationToken)
                && await context.Set<Product>().AsNoTracking().AnyAsync(value => value.Id == productId && value.Status == ProductStatus.Draft, cancellationToken)
                && await context.Set<AuditEntry>().AnyAsync(value => value.TargetId == productId && value.Operation == "Product.ActivityChange.Draft", cancellationToken)
                && await context.Set<AuditEntry>().AnyAsync(value => value.TargetId == storeId && value.Operation == "Store.ActivityChange.Approve", cancellationToken);
            throw new IOException("Test-only failure after all combined activity changes saved.");
        }
    }
    private sealed class ConcurrentProductWrite(SqlDatabase database, Guid productId) : SaveChangesInterceptor
    {
        public bool Wrote { get; private set; }
        public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            if (Wrote || !eventData.Context!.ChangeTracker.Entries<Product>().Any(value => value.Entity.Id == productId && value.Entity.Status == ProductStatus.Draft)) return result;
            await using var competing = database.CreateContext();
            await competing.Database.ExecuteSqlInterpolatedAsync($"UPDATE catalog.Products SET Name=N'concurrent writer' WHERE Id={productId}", cancellationToken); Wrote = true; return result;
        }
    }
}
