using System.Net;
using System.Net.Http.Json;
using HawalekNow.Application.Modules.Catalog;
using HawalekNow.Application.Shared.Results;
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

namespace HawalekNow.IntegrationTests;

public sealed class ProductAvailabilityTests(SqlDatabase database) : IClassFixture<SqlDatabase>
{
    private static async Task<ProductDto> PublishAsync(SqlDatabase database, ProductPublicationSetup setup, TimeProvider? clock = null)
    {
        await using var context = database.CreateContext();
        var result = await ProductPublicationTestData.Service(context, clock).PublishAsync(setup.Owner.Id, setup.Product.Id, ProductPublicationTestData.Version(setup.Product), default);
        Assert.True(result.IsSuccess); return result.Value;
    }
    private static async Task<HttpResponseMessage> SaveAsync(HttpClient client, ProductDto product, Guid branchId, ProductListingWrite write)
    {
        using var request = new HttpRequestMessage(HttpMethod.Put, $"/api/v1/merchants/products/{product.Id}/listings/{branchId}") { Content = JsonContent.Create(write) };
        await BrowserRequests.AddCsrfAsync(client, request); return await client.SendAsync(request);
    }

    [Theory]
    [InlineData("Available")]
    [InlineData("Limited")]
    [InlineData("Unavailable")]
    public async Task Approved_owner_updates_published_branch_price_and_each_availability_directly_without_new_approval_or_outbox(string availability)
    {
        var clock = new ManualTimeProvider(TimeProvider.System.GetUtcNow()); await using var factory = new IdentityApiFactory(database, clock);
        var setup = await ProductPublicationTestData.CreateAsync(database, factory, listings: 2); clock.Advance(TimeProvider.System.GetUtcNow() - clock.GetUtcNow());
        var product = await PublishAsync(database, setup, clock); var listing = product.Listings[0]; var other = product.Listings[1];
        using var owner = factory.CreateHttpsClient(); using var guest = factory.CreateHttpsClient(); await MerchantTestAccounts.LoginAsync(owner, setup.Owner);
        int outbox; await using (var before = database.CreateContext()) outbox = await before.Set<OutboxMessage>().CountAsync();
        clock.Advance(TimeSpan.FromMinutes(1));
        using var response = await SaveAsync(owner, product, listing.BranchId, new(product.RowVersion, 149.50m, availability, listing.RowVersion));
        Assert.Equal(HttpStatusCode.OK, response.StatusCode); var updated = (await response.Content.ReadFromJsonAsync<ProductDto>())!;
        Assert.Equal("Published", updated.Status); Assert.Equal(clock.GetUtcNow(), updated.LastUpdatedAt); Assert.NotEqual(product.RowVersion, updated.RowVersion);
        var changed = updated.Listings.Single(value => value.BranchId == listing.BranchId);
        Assert.Equal(149.50m, changed.Price); Assert.Equal(availability, changed.Availability); Assert.Equal(clock.GetUtcNow(), changed.LastUpdatedAt); Assert.NotEqual(listing.RowVersion, changed.RowVersion);
        Assert.Equal(other, updated.Listings.Single(value => value.BranchId == other.BranchId));
        using var publicResponse = await guest.GetAsync($"/api/v1/products/{product.Id}"); Assert.Equal(HttpStatusCode.OK, publicResponse.StatusCode);
        var visible = (await publicResponse.Content.ReadFromJsonAsync<PublicProductDto>())!;
        Assert.Equal(clock.GetUtcNow(), visible.LastUpdatedAt); Assert.Equal(availability, visible.Listings.Single(value => value.BranchId == listing.BranchId).Availability);
        await using var read = database.CreateContext(); Assert.Equal(outbox, await read.Set<OutboxMessage>().CountAsync());
        Assert.Single(await read.Set<AuditEntry>().Where(value => value.TargetId == product.Id && value.Operation == "Product.Listing.Edit").ToArrayAsync());
        Assert.Equal(MerchantApprovalStatus.Approved, (await read.Set<MerchantAccount>().SingleAsync(value => value.Id == setup.Owner.ProfileId)).Status);
    }

    [Fact]
    public async Task Repeating_identical_update_at_frozen_time_changes_both_SQL_versions_without_fabricating_time()
    {
        var clock = new ManualTimeProvider(TimeProvider.System.GetUtcNow()); await using var factory = new IdentityApiFactory(database, clock);
        var setup = await ProductPublicationTestData.CreateAsync(database, factory); clock.Advance(TimeProvider.System.GetUtcNow() - clock.GetUtcNow());
        var product = await PublishAsync(database, setup, clock); var original = product; var branchId = product.Listings[0].BranchId;
        await using var context = database.CreateContext(); var service = ProductPublicationTestData.Service(context, clock);
        for (var index = 0; index < 2; index++)
        {
            var listing = product.Listings.Single();
            var result = await service.SaveListingAsync(setup.Owner.Id, product.Id, branchId, new(product.RowVersion, listing.Price, listing.Availability, listing.RowVersion), default);
            Assert.True(result.IsSuccess); var next = result.Value;
            Assert.Equal(clock.GetUtcNow(), next.LastUpdatedAt); Assert.Equal(clock.GetUtcNow(), next.Listings.Single().LastUpdatedAt);
            Assert.NotEqual(product.RowVersion, next.RowVersion); Assert.NotEqual(listing.RowVersion, next.Listings.Single().RowVersion); product = next;
        }
        Assert.Equal("Published", product.Status);
        Assert.Equal(ErrorKind.Conflict, (await service.SaveListingAsync(setup.Owner.Id, product.Id, branchId, new(original.RowVersion, 20, "Limited", original.Listings[0].RowVersion), default)).Error?.Kind);
        Assert.Equal(ErrorKind.Conflict, (await service.SaveListingAsync(setup.Owner.Id, product.Id, branchId, new(product.RowVersion, 20, "Limited", original.Listings[0].RowVersion), default)).Error?.Kind);
        Assert.Equal(2, await context.Set<AuditEntry>().CountAsync(value => value.TargetId == product.Id && value.Operation == "Product.Listing.Edit"));
    }

    [Fact]
    public async Task Old_unavailable_product_and_real_photo_remain_public_after180days_and_shared_reconciliation_retains_both_variants()
    {
        var clock = new ManualTimeProvider(TimeProvider.System.GetUtcNow()); var root = StoreTestData.Root(); var files = new LocalFileStorage(root, clock);
        await using var factory = new IdentityApiFactory(database, clock, settings: new Dictionary<string, string?> { ["FileStorage:Root"] = root });
        var setup = await ProductPublicationTestData.CreateAsync(database, factory, images: 0); clock.Advance(TimeProvider.System.GetUtcNow() - clock.GetUtcNow());
        ProductDto product;
        await using (var context = database.CreateContext())
        {
            product = (await ProductImageTestData.Service(database, context, files, clock).UploadAsync(setup.Owner.Id, setup.Product.Id,
                ProductPublicationTestData.Version(setup.Product), new MemoryStream(StorageTestImages.Png()), default)).Value;
            var service = ProductPublicationTestData.Service(context, clock);
            product = (await service.PublishAsync(setup.Owner.Id, product.Id, product.RowVersion, default)).Value;
            var listing = product.Listings.Single();
            product = (await service.SaveListingAsync(setup.Owner.Id, product.Id, listing.BranchId, new(product.RowVersion, 0, "Unavailable", listing.RowVersion), default)).Value;
        }
        var lastUpdated = product.LastUpdatedAt; clock.Advance(TimeSpan.FromDays(180));
        await using (var context = database.CreateContext()) Assert.Equal(0, await new LogoReconciliationJob(files, StoreTestData.LogoCleanup(context, files), clock).RunAsync(default));
        using var guest = factory.CreateHttpsClient(); using var response = await guest.GetAsync($"/api/v1/products/{product.Id}"); Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var visible = (await response.Content.ReadFromJsonAsync<PublicProductDto>())!; Assert.Equal(lastUpdated, visible.LastUpdatedAt);
        Assert.Equal("Unavailable", visible.Listings.Single().Availability); Assert.Equal(lastUpdated, visible.Listings.Single().LastUpdatedAt);
        foreach (var variant in new[] { "display", "thumbnail" })
        { using var photo = await guest.GetAsync($"/api/v1/products/{product.Id}/images/{product.Images[0].Id}/{variant}"); Assert.Equal(HttpStatusCode.OK, photo.StatusCode); }
    }

    [Fact]
    public async Task Failure_after_actual_SQL_save_rolls_back_published_price_product_timestamp_and_audit_together()
    {
        var clock = new ManualTimeProvider(TimeProvider.System.GetUtcNow()); await using var factory = new IdentityApiFactory(database, clock);
        var setup = await ProductPublicationTestData.CreateAsync(database, factory); clock.Advance(TimeProvider.System.GetUtcNow() - clock.GetUtcNow());
        var product = await PublishAsync(database, setup, clock); var listing = product.Listings.Single(); clock.Advance(TimeSpan.FromMinutes(5));
        var failure = new FailAfterPriceSaved(product.Id, listing.Id, clock.GetUtcNow());
        var options = new DbContextOptionsBuilder<HawalekDbContext>().UseSqlServer(database.ConnectionString, sql => sql.UseNetTopologySuite()).AddInterceptors(failure).Options;
        await using (var context = new HawalekDbContext(options))
        {
            var result = await ProductPublicationTestData.Service(context, clock).SaveListingAsync(setup.Owner.Id, product.Id, listing.BranchId,
                new(product.RowVersion, 250, "Limited", listing.RowVersion), default); Assert.Equal(ErrorKind.Conflict, result.Error?.Kind);
        }
        Assert.True(failure.SawAllChanges);
        await using var read = database.CreateContext(); var after = await read.Set<Product>().SingleAsync(value => value.Id == product.Id);
        var price = await read.Set<ProductListing>().SingleAsync(value => value.Id == listing.Id);
        Assert.Equal(product.RowVersion, Convert.ToBase64String(after.RowVersion)); Assert.Equal(product.LastUpdatedAt, after.LastUpdatedAt); Assert.Equal(ProductStatus.Published, after.Status);
        Assert.Equal(listing.Price, price.Price); Assert.Equal(listing.Availability, price.Availability.ToString()); Assert.Equal(listing.LastUpdatedAt, price.LastUpdatedAt);
        Assert.Equal(listing.RowVersion, Convert.ToBase64String(price.RowVersion));
        Assert.False(await read.Set<AuditEntry>().AnyAsync(value => value.TargetId == product.Id && value.Operation == "Product.Listing.Edit"));
    }

    [Fact]
    public async Task Concurrent_published_updates_with_same_versions_commit_one_price_and_one_audit()
    {
        await using var factory = new IdentityApiFactory(database); var setup = await ProductPublicationTestData.CreateAsync(database, factory);
        var product = await PublishAsync(database, setup); var listing = product.Listings.Single();
        await using var first = database.CreateContext(); await using var second = database.CreateContext();
        var results = await Task.WhenAll(ProductPublicationTestData.Service(first).SaveListingAsync(setup.Owner.Id, product.Id, listing.BranchId, new(product.RowVersion, 120, "Limited", listing.RowVersion), default),
            ProductPublicationTestData.Service(second).SaveListingAsync(setup.Owner.Id, product.Id, listing.BranchId, new(product.RowVersion, 140, "Unavailable", listing.RowVersion), default));
        var winner = Assert.Single(results, value => value.IsSuccess).Value; Assert.Single(results, value => value.Error?.Kind == ErrorKind.Conflict);
        await using var read = database.CreateContext(); Assert.Equal(winner.Listings.Single().Price, (await read.Set<ProductListing>().SingleAsync(value => value.Id == listing.Id)).Price);
        Assert.Single(await read.Set<AuditEntry>().Where(value => value.TargetId == product.Id && value.Operation == "Product.Listing.Edit").ToArrayAsync());
    }

    [Fact]
    public async Task Published_updates_keep_live_owner_and_store_permissions_and_cannot_mutate_a_foreign_store()
    {
        await using var factory = new IdentityApiFactory(database); var setup = await ProductPublicationTestData.CreateAsync(database, factory);
        var other = await MerchantTestAccounts.CreateAsync(factory, AccountType.Merchant); var product = await PublishAsync(database, setup); var listing = product.Listings.Single();
        using var owner = factory.CreateHttpsClient(); using var stranger = factory.CreateHttpsClient(); await MerchantTestAccounts.LoginAsync(owner, setup.Owner); await MerchantTestAccounts.LoginAsync(stranger, other);
        var write = new ProductListingWrite(product.RowVersion, 200, "Limited", listing.RowVersion);
        using (var response = await SaveAsync(stranger, product, listing.BranchId, write)) Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        await using (var context = database.CreateContext())
        { Assert.True((await context.Set<Store>().SingleAsync(value => value.Id == setup.Store.Id)).TryModerate(StoreModerationAction.Suspend, "live restriction")); await context.SaveChangesAsync(); }
        using (var response = await SaveAsync(owner, product, listing.BranchId, write)) Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        await using var read = database.CreateContext(); Assert.Equal(listing.Price, (await read.Set<ProductListing>().SingleAsync(value => value.Id == listing.Id)).Price);
        Assert.False(await read.Set<AuditEntry>().AnyAsync(value => value.TargetId == product.Id && value.Operation == "Product.Listing.Edit"));
    }

    private sealed class FailAfterPriceSaved(Guid productId, Guid listingId, DateTimeOffset expectedTime) : SaveChangesInterceptor
    {
        public bool SawAllChanges { get; private set; }
        public override async ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
        {
            var context = (HawalekDbContext)eventData.Context!;
            SawAllChanges = context.Database.CurrentTransaction is not null &&
                await context.Set<ProductListing>().AsNoTracking().AnyAsync(value => value.Id == listingId && value.Price == 250 && value.Availability == ProductAvailability.Limited && value.LastUpdatedAt == expectedTime, cancellationToken) &&
                await context.Set<Product>().AsNoTracking().AnyAsync(value => value.Id == productId && value.Status == ProductStatus.Published && value.LastUpdatedAt == expectedTime, cancellationToken) &&
                await context.Set<AuditEntry>().AnyAsync(value => value.TargetId == productId && value.Operation == "Product.Listing.Edit", cancellationToken);
            throw new DbUpdateException("Test-only failure after persisted published price/product/audit, before Commit.");
        }
    }
}
