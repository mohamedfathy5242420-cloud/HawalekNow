using HawalekNow.Application.Modules.Catalog;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Modules.Identity;
using HawalekNow.Domain.Modules.Merchants;
using HawalekNow.Domain.Shared.Auditing;
using HawalekNow.Infrastructure.Modules.Catalog;
using HawalekNow.Infrastructure.Modules.Identity;
using HawalekNow.Infrastructure.Modules.Merchants;
using HawalekNow.Infrastructure.Shared.Persistence;
using HawalekNow.Infrastructure.Shared.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace HawalekNow.IntegrationTests;

public sealed class ProductDraftPersistenceTests(SqlDatabase database) : IClassFixture<SqlDatabase>, IAsyncLifetime
{
    private readonly IdentityApiFactory factory = new(database);
    public Task InitializeAsync() { _ = factory.Services; return Task.CompletedTask; }
    public Task DisposeAsync() => factory.DisposeAsync().AsTask();
    private static ProductDraftService Service(HawalekDbContext context) => new(context,
        new StoreContentAccess(context, new MerchantStoreAccess(context, new AccountAccess(context, new IdentityStateLock(context)))), new CatalogTreeLock(context), TimeProvider.System);
    private async Task<(MerchantTestAccount Owner, Guid StoreId)> SeedAsync()
    {
        var owner = await MerchantTestAccounts.CreateAsync(factory, AccountType.Merchant);
        var store = await StoreTestData.CreateAsync(database, owner, new LocalFileStorage(StoreTestData.Root(), TimeProvider.System)); return (owner, store.Id);
    }

    [Fact]
    public async Task Failure_after_real_SQL_save_rolls_back_product_and_audit_together()
    {
        var seed = await SeedAsync(); var failure = new FailAfterProductSaved();
        var options = new DbContextOptionsBuilder<HawalekDbContext>().UseSqlServer(database.ConnectionString, sql => sql.UseNetTopologySuite()).AddInterceptors(failure).Options;
        await using (var context = new HawalekDbContext(options))
        {
            var result = await Service(context).CreateAsync(seed.Owner.Id, seed.StoreId, new("rollback", "details"), default);
            Assert.Equal(ErrorKind.Conflict, result.Error?.Kind);
        }
        Assert.True(failure.SawProductAndAudit); Assert.NotEqual(Guid.Empty, failure.ProductId);
        await using var read = database.CreateContext(); Assert.False(await read.Set<Product>().AnyAsync(value => value.Id == failure.ProductId));
        Assert.False(await read.Set<AuditEntry>().AnyAsync(value => value.TargetId == failure.ProductId));
    }

    [Fact]
    public async Task Direct_service_checks_live_identity_merchant_state_and_store_ownership_without_Controller()
    {
        var seed = await SeedAsync(); var other = await MerchantTestAccounts.CreateAsync(factory, AccountType.Merchant);
        var customer = await MerchantTestAccounts.CreateAsync(factory, AccountType.Customer);
        await using var context = database.CreateContext(); var service = Service(context); var write = new ProductCreateWrite("name", "details");
        Assert.Equal(ErrorKind.NotFound, (await service.CreateAsync(other.Id, seed.StoreId, write, default)).Error?.Kind);
        Assert.Equal(ErrorKind.Forbidden, (await service.CreateAsync(customer.Id, seed.StoreId, write, default)).Error?.Kind);
        var profile = await context.Set<MerchantAccount>().SingleAsync(value => value.Id == seed.Owner.ProfileId);
        Assert.True(profile.TryReview(MerchantApprovalStatus.Approved)); Assert.True(profile.TrySuspend()); await context.SaveChangesAsync();
        Assert.Equal(ErrorKind.Forbidden, (await service.CreateAsync(seed.Owner.Id, seed.StoreId, write, default)).Error?.Kind);
        Assert.True(profile.TryReinstate()); await context.SaveChangesAsync();
        await context.Set<ApplicationUser>().Where(value => value.Id == seed.Owner.Id).ExecuteUpdateAsync(set => set.SetProperty(value => value.EmailConfirmed, false));
        Assert.Equal(ErrorKind.Forbidden, (await service.CreateAsync(seed.Owner.Id, seed.StoreId, write, default)).Error?.Kind);
        Assert.False(await context.Set<Product>().AnyAsync(value => value.StoreId == seed.StoreId));
    }

    [Fact]
    public async Task Merchants_contract_requires_an_outer_transaction_and_never_starts_one_itself()
    {
        var seed = await SeedAsync(); await using var context = database.CreateContext();
        var contract = new StoreContentAccess(context, new MerchantStoreAccess(context, new AccountAccess(context, new IdentityStateLock(context))));
        await Assert.ThrowsAsync<InvalidOperationException>(() => contract.OwnerAsync(seed.Owner.Id, seed.StoreId, true, default));
        await using var transaction = await context.BeginAsync(); var result = await contract.OwnerAsync(seed.Owner.Id, seed.StoreId, true, default);
        Assert.True(result.IsSuccess); Assert.False(result.Value.CanPublish); Assert.True(result.Value.CanEdit);
        Assert.NotNull(context.Database.CurrentTransaction);
    }

    private sealed class FailAfterProductSaved : SaveChangesInterceptor
    {
        public bool SawProductAndAudit { get; private set; }
        public Guid ProductId { get; private set; }
        public override async ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
        {
            var context = (HawalekDbContext)eventData.Context!;
            var product = context.ChangeTracker.Entries<Product>().SingleOrDefault()?.Entity;
            if (product is null) return result;
            ProductId = product.Id;
            SawProductAndAudit = context.Database.CurrentTransaction is not null && await context.Set<Product>().AsNoTracking().AnyAsync(value => value.Id == product.Id, cancellationToken)
                && await context.Set<AuditEntry>().AsNoTracking().AnyAsync(value => value.TargetId == product.Id && value.Operation == "Product.CreateDraft", cancellationToken);
            throw new DbUpdateException("Test-only failure after persisted product and audit before commit.");
        }
    }
}
