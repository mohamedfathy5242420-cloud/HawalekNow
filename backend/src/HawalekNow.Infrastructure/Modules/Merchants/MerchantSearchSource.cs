using HawalekNow.Application.Modules.Identity.Contracts;
using HawalekNow.Application.Modules.Merchants.Contracts;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Modules.Merchants;

public sealed class MerchantSearchSource(HawalekDbContext context, IAccountSearchAccess accounts) : IMerchantSearchSource
{
    public IQueryable<MerchantSearchPlace> Places(double? latitude, double? longitude)
    {
        var rows = context.Database.SqlQuery<MerchantSearchPlace>($"""
            SELECT s.Id AS StoreId,a.UserId AS OwnerUserId,s.ActivityId,s.Name AS StoreName,
                   b.Id AS BranchId,b.Name AS BranchName,b.AreaId,b.CityId,b.GovernorateId,
                   CASE WHEN {latitude} IS NULL THEN NULL ELSE b.Position.STDistance(geography::Point({latitude ?? 0},{longitude ?? 0},4326)) END AS DistanceMeters
            FROM merchants.Stores s
            JOIN merchants.Accounts a ON a.Id=s.MerchantAccountId
            JOIN merchants.Branches b ON b.StoreId=s.Id
            WHERE s.IsHidden=0 AND s.IsSuspended=0 AND a.Status=3 AND b.PublicFixedAddressConfirmed=1
            """);
        return rows.Where(value => accounts.ActiveMerchantUserIds.Contains(value.OwnerUserId));
    }
}
