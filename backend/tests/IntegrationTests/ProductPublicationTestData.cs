using HawalekNow.Application.Modules.Merchants;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Modules.Identity;
using HawalekNow.Domain.Modules.Merchants;
using HawalekNow.Infrastructure.Modules.Catalog;
using HawalekNow.Infrastructure.Modules.Identity;
using HawalekNow.Infrastructure.Modules.Merchants;
using HawalekNow.Infrastructure.Shared.Persistence;
using HawalekNow.Infrastructure.Shared.Storage;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.IntegrationTests;

public sealed record ProductPublicationSetup(MerchantTestAccount Owner, MerchantTestAccount Admin, StoreDto Store, Product Product, Category Category, MerchantBranch[] Branches);
public static class ProductPublicationTestData
{
    public static ProductService Service(HawalekDbContext context, TimeProvider? clock = null) => new(context,
        new StoreContentAccess(context, new MerchantStoreAccess(context, new AccountAccess(context, new IdentityStateLock(context)))), new CatalogTreeLock(context), clock ?? TimeProvider.System);
    public static async Task<ProductPublicationSetup> CreateAsync(SqlDatabase database, IdentityApiFactory factory, bool approved = true, int images = 1, int listings = 1)
    {
        var owner = await MerchantTestAccounts.CreateAsync(factory, AccountType.Merchant); var admin = await MerchantTestAccounts.CreateAsync(factory, AccountType.Admin);
        var store = await StoreTestData.CreateAsync(database, owner, new LocalFileStorage(StoreTestData.Root(), TimeProvider.System));
        var path = await BranchTestData.PathAsync(database);
        await using var context = database.CreateContext();
        if (approved)
        {
            var account = await context.Set<MerchantAccount>().SingleAsync(value => value.Id == owner.ProfileId);
            Assert.True(account.TryReview(MerchantApprovalStatus.Approved)); account.RecordReview(admin.Id, null, TimeProvider.System.GetUtcNow());
        }
        var category = Category.Create(store.ActivityId, null, "تصنيف", "Category"); context.Add(category);
        Assert.True(ProductText.TryCreate("منتج نشر", "المقاس M", null, out var text)); var now = TimeProvider.System.GetUtcNow();
        var product = Product.Create(store.Id, text!, category.Id, now);
        for (var index = 0; index < images; index++) product.AddImage(Variant(), Variant(), now);
        Assert.True(BranchDetails.TryCreate("PickupPoint", "نقطة استلام", "عنوان ثابت", path.Governorate, path.City, path.Area, 30, 31, null, null, true, out var details));
        var branches = Enumerable.Range(0, Math.Max(listings, 1)).Select(_ => MerchantBranch.Create(store.Id, details!, WeeklyHours.AllClosed)).ToArray();
        context.AddRange(branches); context.Add(product); await context.SaveChangesAsync();
        for (var index = 0; index < listings; index++) context.Add(ProductListing.Create(product.Id, store.Id, branches[index].Id, 100 + index, ProductAvailability.Available, now));
        await context.SaveChangesAsync(); return new(owner, admin, store, product, category, branches);
    }
    public static ImageVariant Variant() => new(Guid.NewGuid().ToString("N"), 2, 2, 8);
    public static string Version(Product product) => Convert.ToBase64String(product.RowVersion);
}
