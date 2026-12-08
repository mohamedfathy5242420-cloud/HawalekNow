using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Modules.Identity;
using HawalekNow.Domain.Modules.Locations;
using HawalekNow.Domain.Modules.Merchants;
using HawalekNow.Infrastructure.Modules.Identity;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.IntegrationTests;

public static class SearchEligibilityTestData
{
    public static async Task MutateAsync(SqlDatabase database, ProductPublicationSetup seed, string change, Guid? parentId)
    {
        await using var context = database.CreateContext();
        switch (change)
        {
            case "Draft":
                (await context.Set<Product>().SingleAsync(value => value.Id == seed.Product.Id)).MoveToDraft(DateTimeOffset.UtcNow);
                break;
            case "Trash":
                Assert.True((await context.Set<Product>().SingleAsync(value => value.Id == seed.Product.Id)).RequestDelete(seed.Owner.Id, DateTimeOffset.UtcNow));
                break;
            case "HiddenProduct":
                Assert.True((await context.Set<Product>().SingleAsync(value => value.Id == seed.Product.Id)).SetHidden(true, "Eligibility test", DateTimeOffset.UtcNow));
                break;
            case "Purge":
                context.Remove(await context.Set<Product>().SingleAsync(value => value.Id == seed.Product.Id));
                break;
            case "NoImages":
                await context.Set<ProductImage>().Where(value => value.ProductId == seed.Product.Id).ExecuteDeleteAsync();
                break;
            case "NoListings":
                await context.Set<ProductListing>().Where(value => value.ProductId == seed.Product.Id).ExecuteDeleteAsync();
                break;
            case "StoreHidden":
                Assert.True((await context.Set<Store>().SingleAsync(value => value.Id == seed.Store.Id)).TryModerate(StoreModerationAction.Hide, "Eligibility test"));
                break;
            case "StoreSuspended":
                Assert.True((await context.Set<Store>().SingleAsync(value => value.Id == seed.Store.Id)).TryModerate(StoreModerationAction.Suspend, "Eligibility test"));
                break;
            case "MerchantSuspended":
                Assert.True((await context.Set<MerchantAccount>().SingleAsync(value => value.Id == seed.Owner.ProfileId)).TrySuspend());
                break;
            case "MerchantPending":
                var account = await context.Set<MerchantAccount>().SingleAsync(value => value.Id == seed.Owner.ProfileId);
                context.Entry(account).Property(value => value.Status).CurrentValue = MerchantApprovalStatus.Pending;
                break;
            case "IdentitySuspended":
                var user = await context.Set<ApplicationUser>().SingleAsync(value => value.Id == seed.Owner.Id);
                context.Entry(user).Property(value => value.AccessStatus).CurrentValue = AccountAccessStatus.Suspended;
                break;
            case "CategoryInactive":
                (await context.Set<Category>().SingleAsync(value => value.Id == seed.Category.Id)).SetActive(false);
                break;
            case "AncestorInactive":
                (await context.Set<Category>().SingleAsync(value => value.Id == parentId)).SetActive(false);
                break;
            case "ActivityInactive":
                (await context.Set<Activity>().SingleAsync(value => value.Id == seed.Store.ActivityId)).SetActive(false);
                break;
            case "AreaInactive":
                var area = await context.Set<Area>().SingleAsync(value => value.Id == seed.Branches[0].AreaId);
                area.Edit(area.GovernorateId, area.CityId, area.NameAr, area.NameEn, false);
                break;
            case "CityInactive":
                var city = await context.Set<City>().SingleAsync(value => value.Id == seed.Branches[0].CityId);
                city.Edit(city.GovernorateId, city.NameAr, city.NameEn, false);
                break;
            case "GovernorateInactive":
                var governorate = await context.Set<Governorate>().SingleAsync(value => value.Id == seed.Branches[0].GovernorateId);
                governorate.Edit(governorate.NameAr, governorate.NameEn, false);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(change));
        }
        await context.SaveChangesAsync();
    }
}
