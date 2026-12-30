using System.Collections.Immutable;
using HawalekNow.Application.Modules.Identity.Contracts;
using HawalekNow.Application.Modules.Merchants.Abstractions;
using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Domain.Modules.Merchants;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Modules.Merchants;

public sealed class PublicStoreDirectory(HawalekDbContext context, IAccountSearchAccess accounts) : IPublicStoreDirectory
{
    public async Task<Result<MerchantPage<PublicStorePageDto>>> PagesAsync(int page, int pageSize, CancellationToken cancellationToken)
    {
        if (page is < 1 or > 100000 || pageSize is < 1 or > 1000)
            return Result<MerchantPage<PublicStorePageDto>>.Failure(new(ErrorKind.Validation));
        var ids = await context.Set<Store>().AsNoTracking()
            .Where(store => !store.IsHidden && !store.IsSuspended && context.Set<MerchantAccount>().Any(account =>
                account.Id == store.MerchantAccountId && account.Status == MerchantApprovalStatus.Approved &&
                accounts.ActiveMerchantUserIds.Contains(account.UserId)))
            .OrderBy(store => store.Id).Skip((page - 1) * pageSize).Take(pageSize + 1)
            .Select(store => store.Id).ToListAsync(cancellationToken);
        var items = ids.Take(pageSize).Select(id => new PublicStorePageDto(id)).ToImmutableArray();
        return Result<MerchantPage<PublicStorePageDto>>.Success(new(items, page, pageSize, ids.Count > pageSize));
    }
}
