using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Modules.Merchants;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace HawalekNow.IntegrationTests;

public sealed class ProductListingPersistenceTests(SqlDatabase database) : IClassFixture<SqlDatabase>
{
    private static ProductText Text()
    {
        Assert.True(ProductText.TryCreate("منتج", "تفاصيل", null, out var text));
        return text!;
    }

    private async Task<(Product Product, MerchantBranch First, MerchantBranch Second)> SeedAsync()
    {
        await using var context = database.CreateContext();
        var seed = await ProductPersistenceTests.SeedStoreAsync(context);
        var path = await BranchTestData.PathAsync(database);
        Assert.True(BranchDetails.TryCreate("Branch", "فرع", "عنوان ثابت", path.Governorate, path.City, path.Area, 30, 31, null, null, true, out var details));
        var first = MerchantBranch.Create(seed.Store.Id, details!, WeeklyHours.AllClosed);
        var second = MerchantBranch.Create(seed.Store.Id, details!, WeeklyHours.AllClosed);
        var product = Product.Create(seed.Store.Id, Text(), seed.Category.Id, DateTimeOffset.UtcNow);
        context.AddRange(first, second, product);
        await context.SaveChangesAsync();
        return (product, first, second);
    }

    private static ProductListing Listing(Product product, Guid branchId, decimal price = 20, ProductAvailability availability = ProductAvailability.Available) => ProductListing.Create(product.Id, product.StoreId, branchId, price, availability, DateTimeOffset.UtcNow);
    [Fact]
    public async Task Two_branches_persist_independent_price_availability_and_real_versions()
    {
        var seed = await SeedAsync();
        await using var context = database.CreateContext();
        var first = Listing(seed.Product, seed.First.Id, 12.25m);
        var second = Listing(seed.Product, seed.Second.Id, 30, ProductAvailability.Unavailable);
        context.AddRange(first, second);
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();
        var saved = await context.Set<ProductListing>().Where(value => value.ProductId == seed.Product.Id).ToArrayAsync();
        Assert.Equal(12.25m, saved.Single(value => value.BranchId == seed.First.Id).Price);
        Assert.Equal(ProductAvailability.Unavailable, saved.Single(value => value.BranchId == seed.Second.Id).Availability);
        Assert.All(saved, value => Assert.Equal(8, value.RowVersion.Length));
        Assert.False(context.Database.HasPendingModelChanges());
    }

    [Fact]
    public async Task Composite_SQL_foreign_keys_reject_cross_store_branches_forged_store_and_missing_references()
    {
        var own = await SeedAsync();
        var other = await SeedAsync();
        await using var context = database.CreateContext();
        foreach (var invalid in new[]
        {
            Listing(own.Product, other.First.Id),
            ProductListing.Create(own.Product.Id, other.Product.StoreId, other.First.Id, 10, ProductAvailability.Available, DateTimeOffset.UtcNow),
            Listing(own.Product, Guid.NewGuid()),
            ProductListing.Create(Guid.NewGuid(), own.Product.StoreId, own.First.Id, 10, ProductAvailability.Available, DateTimeOffset.UtcNow)
        }

        )
        {
            context.Add(invalid);
            var error = await Assert.ThrowsAsync<DbUpdateException>(() => context.SaveChangesAsync());
            Assert.Equal(547, Assert.IsType<SqlException>(error.InnerException).Number);
            context.ChangeTracker.Clear();
        }

        Assert.False(await context.Set<ProductListing>().AnyAsync(value => value.ProductId == own.Product.Id));
    }

    [Fact]
    public async Task Concurrent_duplicate_inserts_allow_exactly_one_row_and_actual_unique_error()
    {
        var seed = await SeedAsync();
        await using var first = database.CreateContext();
        await using var second = database.CreateContext();
        async Task<bool> InsertAsync(HawalekDbContext context)
        {
            context.Add(Listing(seed.Product, seed.First.Id));
            try
            {
                await context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException error) when (error.InnerException is SqlException { Number: 2601 or 2627 })
            {
                return false;
            }
        }

        var results = await Task.WhenAll(InsertAsync(first), InsertAsync(second));
        Assert.Single(results, value => value);
        await using var read = database.CreateContext();
        Assert.Single(await read.Set<ProductListing>().Where(value => value.ProductId == seed.Product.Id).ToArrayAsync());
    }

    [Fact]
    public async Task Stale_listing_writes_and_transaction_rollback_do_not_overwrite_the_winner()
    {
        var seed = await SeedAsync();
        await using var first = database.CreateContext();
        var listing = Listing(seed.Product, seed.First.Id);
        first.Add(listing);
        await first.SaveChangesAsync();
        await using var second = database.CreateContext();
        var stale = await second.Set<ProductListing>().SingleAsync(value => value.Id == listing.Id);
        listing.Update(25, ProductAvailability.Limited, DateTimeOffset.UtcNow);
        await first.SaveChangesAsync();
        stale.Update(40, ProductAvailability.Unavailable, DateTimeOffset.UtcNow);
        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => second.SaveChangesAsync());
        await using (var transaction = await first.BeginAsync())
        {
            listing.Update(50, ProductAvailability.Unavailable, DateTimeOffset.UtcNow);
            await first.SaveChangesAsync();
        }

        first.ChangeTracker.Clear();
        var saved = await first.Set<ProductListing>().SingleAsync(value => value.Id == listing.Id);
        Assert.Equal(25, saved.Price);
        Assert.Equal(ProductAvailability.Limited, saved.Availability);
    }

    [Fact]
    public async Task SQL_protects_references_and_values_and_store_cascade_has_no_multiple_path_failure()
    {
        var seed = await SeedAsync();
        var other = await SeedAsync();
        await using var context = database.CreateContext();
        var listing = Listing(seed.Product, seed.First.Id);
        context.Add(listing);
        await context.SaveChangesAsync();
        await Assert.ThrowsAsync<SqlException>(() => context.Set<MerchantBranch>().Where(value => value.Id == seed.First.Id).ExecuteDeleteAsync());
        await Assert.ThrowsAsync<SqlException>(() => context.Database.ExecuteSqlInterpolatedAsync($"UPDATE merchants.Branches SET StoreId={other.Product.StoreId} WHERE Id={seed.First.Id}"));
        await Assert.ThrowsAsync<SqlException>(() => context.Database.ExecuteSqlInterpolatedAsync($"UPDATE catalog.Products SET StoreId={other.Product.StoreId} WHERE Id={seed.Product.Id}"));
        await Assert.ThrowsAsync<SqlException>(() => context.Database.ExecuteSqlInterpolatedAsync($"UPDATE catalog.ProductListings SET Price=-1 WHERE Id={listing.Id}"));
        await Assert.ThrowsAsync<SqlException>(() => context.Database.ExecuteSqlInterpolatedAsync($"UPDATE catalog.ProductListings SET Availability=99 WHERE Id={listing.Id}"));
        await context.Set<Store>().Where(value => value.Id == seed.Product.StoreId).ExecuteDeleteAsync();
        Assert.False(await context.Set<ProductListing>().AnyAsync(value => value.Id == listing.Id));
        Assert.False(await context.Set<Product>().AnyAsync(value => value.Id == seed.Product.Id));
        Assert.False(await context.Set<MerchantBranch>().AnyAsync(value => value.StoreId == seed.Product.StoreId));
        Assert.True(await context.Set<Store>().AnyAsync(value => value.Id == other.Product.StoreId));
    }

    [Fact]
    public async Task Listing_migration_down_and_up_preserves_existing_product_and_branch_versions()
    {
        await using var isolated = new SqlDatabase();
        await isolated.InitializeAsync();
        await using var context = isolated.CreateContext();
        var seed = await ProductPersistenceTests.SeedStoreAsync(context);
        var path = await BranchTestData.PathAsync(isolated);
        Assert.True(BranchDetails.TryCreate("PickupPoint", "نقطة استلام", "عنوان ثابت", path.Governorate, path.City, path.Area, 30, 31, null, null, true, out var details));
        var branch = MerchantBranch.Create(seed.Store.Id, details!, WeeklyHours.AllClosed);
        context.Add(branch);
        var product = Product.Create(seed.Store.Id, Text(), seed.Category.Id, DateTimeOffset.UtcNow);
        context.Add(product);
        await context.SaveChangesAsync();
        var version = product.RowVersion.ToArray();
        var branchVersion = branch.RowVersion.ToArray();
        await context.GetService<IMigrator>().MigrateAsync("20261129074908_P05ProductModel");
        context.ChangeTracker.Clear();
        // The current Product model contains columns introduced after this historical schema.
        // Project only the original column while downgraded; verify the complete entity after upgrading.
        await context.Database.OpenConnectionAsync();
        try
        {
            await using var command = context.Database.GetDbConnection().CreateCommand();
            command.CommandText = "SELECT [RowVersion] FROM [catalog].[Products] WHERE [Id]=@id";
            var parameter = command.CreateParameter();
            parameter.ParameterName = "@id";
            parameter.Value = product.Id;
            command.Parameters.Add(parameter);
            Assert.Equal(version, Assert.IsType<byte[]>(await command.ExecuteScalarAsync()));
        }
        finally
        {
            await context.Database.CloseConnectionAsync();
        }

        Assert.True(await context.Set<Store>().AnyAsync(value => value.Id == seed.Store.Id));
        Assert.Equal(branchVersion, (await context.Set<MerchantBranch>().SingleAsync(value => value.Id == branch.Id)).RowVersion);
        await context.Database.MigrateAsync();
        Assert.False(context.Database.HasPendingModelChanges());
        Assert.Equal(version, (await context.Set<Product>().SingleAsync(value => value.Id == product.Id)).RowVersion);
        Assert.Equal(branchVersion, (await context.Set<MerchantBranch>().SingleAsync(value => value.Id == branch.Id)).RowVersion);
    }
}
