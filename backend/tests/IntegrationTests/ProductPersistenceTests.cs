using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Modules.Identity;
using HawalekNow.Domain.Modules.Merchants;
using HawalekNow.Infrastructure.Modules.Identity;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace HawalekNow.IntegrationTests;

public sealed class ProductPersistenceTests(SqlDatabase database) : IClassFixture<SqlDatabase>
{
    private const string P04Migration = "20261127171325_P04StoreModeration";
    private static ProductText Text(string name = "منتج")
    {
        Assert.True(ProductText.TryCreate(name, "المقاس M\nColour blue", "خامة Cotton", out var text));
        return text!;
    }

    private static ImageVariant Variant() => new(Guid.NewGuid().ToString("N"), 100, 80, 200);
    internal static async Task<(Store Store, Category Category)> SeedStoreAsync(HawalekDbContext context)
    {
        var name = "p05" + Guid.NewGuid().ToString("N");
        var user = ApplicationUser.Create(AccountType.Merchant, name, name + "@example.invalid");
        // This persistence fixture bypasses UserManager; supply its required normalized columns explicitly.
        user.NormalizedUserName = name.ToUpperInvariant();
        user.NormalizedEmail = user.Email!.ToUpperInvariant();
        var merchant = MerchantAccount.CreatePending(user.Id);
        var activity = Activity.Create("نشاط " + name, "Activity " + name);
        var category = Category.Create(activity.Id, null, "تصنيف", "Category");
        Assert.True(StoreDetails.TryCreate("متجر", "+201112345678", null, null, null, null, out var details));
        var store = Store.Create(merchant.Id, activity.Id, details!);
        context.AddRange(user, merchant, activity, category);
        await context.SaveChangesAsync();
        context.Add(store);
        await context.SaveChangesAsync();
        return (store, category);
    }

    [Fact]
    public async Task Unicode_draft_and_image_metadata_round_trip_with_real_rowversion_and_exact_model()
    {
        await using var context = database.CreateContext();
        var seed = await SeedStoreAsync(context);
        var now = DateTimeOffset.UtcNow;
        var product = Product.Create(seed.Store.Id, Text(), seed.Category.Id, now);
        product.AddImage(Variant(), Variant(), now);
        product.AddImage(Variant(), Variant(), now);
        context.Add(product);
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();
        var saved = await context.Set<Product>().Include(value => value.Images).SingleAsync(value => value.Id == product.Id);
        Assert.Equal("منتج", saved.Name);
        Assert.Equal("المقاس M\nColour blue", saved.Details);
        Assert.Equal("خامة Cotton", saved.Notes);
        Assert.Equal(ProductStatus.Draft, saved.Status);
        Assert.Equal(now, saved.CreatedAt);
        Assert.Equal(8, saved.RowVersion.Length);
        Assert.Equal(2, saved.Images.Count);
        Assert.Single(saved.Images, value => value.IsPrimary);
        Assert.All(saved.Images, image =>
        {
            Assert.Equal(100, image.DisplayWidth);
            Assert.Equal(200, image.ThumbnailLength);
        });
        Assert.False(context.Database.HasPendingModelChanges());
        Assert.Contains(await context.Database.GetAppliedMigrationsAsync(), migration => migration.Contains("P05ProductModel"));
    }

    [Fact]
    public async Task Stale_write_is_rejected_and_saved_changes_roll_back_without_commit()
    {
        await using var context = database.CreateContext();
        var seed = await SeedStoreAsync(context);
        var product = Product.Create(seed.Store.Id, Text(), null, DateTimeOffset.UtcNow);
        context.Add(product);
        await context.SaveChangesAsync();
        await using var staleContext = database.CreateContext();
        var stale = await staleContext.Set<Product>().SingleAsync(value => value.Id == product.Id);
        product.Update(Text("winner"), null, DateTimeOffset.UtcNow);
        await context.SaveChangesAsync();
        stale.Update(Text("stale"), null, DateTimeOffset.UtcNow);
        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => staleContext.SaveChangesAsync());
        await using (var transaction = await context.BeginAsync())
        {
            product.Update(Text("rollback"), seed.Category.Id, DateTimeOffset.UtcNow);
            await context.SaveChangesAsync();
        }

        context.ChangeTracker.Clear();
        var saved = await context.Set<Product>().SingleAsync(value => value.Id == product.Id);
        Assert.Equal("winner", saved.Name);
        Assert.Null(saved.CategoryId);
    }

    [Fact]
    public async Task SQL_protects_store_category_status_required_text_image_slots_and_primary_uniqueness()
    {
        await using var context = database.CreateContext();
        var seed = await SeedStoreAsync(context);
        var missingStore = Product.Create(Guid.NewGuid(), Text(), null, DateTimeOffset.UtcNow);
        context.Add(missingStore);
        await Assert.ThrowsAsync<DbUpdateException>(() => context.SaveChangesAsync());
        context.ChangeTracker.Clear();
        var product = Product.Create(seed.Store.Id, Text(), seed.Category.Id, DateTimeOffset.UtcNow);
        context.Add(product);
        product.AddImage(Variant(), Variant(), DateTimeOffset.UtcNow);
        product.AddImage(Variant(), Variant(), DateTimeOffset.UtcNow);
        await context.SaveChangesAsync();
        await Assert.ThrowsAsync<SqlException>(() => context.Set<Category>().Where(value => value.Id == seed.Category.Id).ExecuteDeleteAsync());
        await Assert.ThrowsAsync<SqlException>(() => context.Database.ExecuteSqlInterpolatedAsync($"UPDATE catalog.Products SET CategoryId={Guid.NewGuid()} WHERE Id={product.Id}"));
        await Assert.ThrowsAsync<SqlException>(() => context.Database.ExecuteSqlInterpolatedAsync($"UPDATE catalog.Products SET Status=99 WHERE Id={product.Id}"));
        await Assert.ThrowsAsync<SqlException>(() => context.Database.ExecuteSqlInterpolatedAsync($"UPDATE catalog.Products SET Name=N' ' WHERE Id={product.Id}"));
        await Assert.ThrowsAsync<SqlException>(() => context.Database.ExecuteSqlInterpolatedAsync($"UPDATE catalog.Products SET Details=N'' WHERE Id={product.Id}"));
        await Assert.ThrowsAsync<SqlException>(() => context.Database.ExecuteSqlInterpolatedAsync($"UPDATE catalog.ProductImages SET IsPrimary=1 WHERE ProductId={product.Id}"));
        await Assert.ThrowsAsync<SqlException>(() => context.Database.ExecuteSqlInterpolatedAsync($"UPDATE catalog.ProductImages SET Position=6 WHERE ProductId={product.Id}"));
        await Assert.ThrowsAsync<SqlException>(() => context.Database.ExecuteSqlInterpolatedAsync($"UPDATE catalog.ProductImages SET Position=1 WHERE ProductId={product.Id}"));
        Assert.Equal(2, await context.Set<ProductImage>().CountAsync(value => value.ProductId == product.Id));
    }

    [Fact]
    public async Task Migration_up_and_down_preserve_existing_P04_store_and_identity_on_fixture_owned_database()
    {
        await using var legacy = new SqlDatabase
        {
            InitialMigration = P04Migration
        };
        await legacy.InitializeAsync();
        await using var context = legacy.CreateContext();
        var seed = await SeedStoreAsync(context);
        await context.Database.MigrateAsync();
        var product = Product.Create(seed.Store.Id, Text(), seed.Category.Id, DateTimeOffset.UtcNow);
        context.Add(product);
        product.AddImage(Variant(), Variant(), DateTimeOffset.UtcNow);
        await context.SaveChangesAsync();
        var storeVersion = seed.Store.RowVersion.ToArray();
        await context.GetService<IMigrator>().MigrateAsync(P04Migration);
        context.ChangeTracker.Clear();
        Assert.Equal(storeVersion, (await context.Set<Store>().SingleAsync(value => value.Id == seed.Store.Id)).RowVersion);
        Assert.True(await context.Set<MerchantAccount>().AnyAsync(value => value.Id == seed.Store.MerchantAccountId));
        await context.Database.MigrateAsync();
        Assert.Empty(await context.Set<Product>().ToArrayAsync());
        Assert.True(await context.Set<Store>().AnyAsync(value => value.Id == seed.Store.Id));
        Assert.False(context.Database.HasPendingModelChanges());
    }
}
