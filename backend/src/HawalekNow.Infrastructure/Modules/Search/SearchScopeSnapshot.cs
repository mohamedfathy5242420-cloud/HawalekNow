using System.Text.Json;
using HawalekNow.Application.Modules.Merchants.Contracts;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Modules.Search;

public static class SearchScopeSnapshot
{
    public static IQueryable<SearchPlaceSnapshot> Query(HawalekDbContext context, IReadOnlyList<MerchantSearchPlace> places)
    {
        // The owning contracts already checked live eligibility and geography inside
        // this read transaction. No coordinates, owner identities or SQL fragments
        // are copied. OPENJSON gives the page query a separate scoped relation and
        // avoids repeatedly probing every product/branch combination.
        var json = JsonSerializer.Serialize(places.Select(value => new SearchPlaceSnapshot
        {
            StoreId = value.StoreId,
            ActivityId = value.ActivityId,
            StoreName = value.StoreName,
            BranchId = value.BranchId,
            BranchName = value.BranchName,
            AreaId = value.AreaId,
            DistanceMeters = value.DistanceMeters
        }));
        return context.Database.SqlQuery<SearchPlaceSnapshot>($"""
            SELECT StoreId,ActivityId,StoreName,BranchId,BranchName,AreaId,DistanceMeters
            FROM OPENJSON({json}) WITH(
                StoreId uniqueidentifier '$.StoreId',
                ActivityId uniqueidentifier '$.ActivityId',
                StoreName nvarchar(200) '$.StoreName',
                BranchId uniqueidentifier '$.BranchId',
                BranchName nvarchar(200) '$.BranchName',
                AreaId uniqueidentifier '$.AreaId',
                DistanceMeters float '$.DistanceMeters')
            """);
    }
}
