using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Modules.Search;

public static class SearchIndexLock
{
    public static Task AcquireAsync(HawalekDbContext context, bool write, CancellationToken cancellationToken)
    {
        if (context.Database.CurrentTransaction is null)
            throw new InvalidOperationException("Search index coordination requires the owning transaction.");
        return context.Database.ExecuteSqlInterpolatedAsync($"""
            DECLARE @result int;
            EXEC @result=sys.sp_getapplock @Resource=N'search-projection-v1',@LockMode={(write ? "Exclusive" : "Shared")},@LockOwner=N'Transaction',@LockTimeout=10000;
            IF @result<0 THROW 51030,N'Search index coordination unavailable.',1;
            """, cancellationToken);
    }
}
