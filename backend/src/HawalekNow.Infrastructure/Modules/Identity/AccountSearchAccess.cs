using HawalekNow.Application.Modules.Identity.Contracts;
using HawalekNow.Domain.Modules.Identity;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HawalekNow.Infrastructure.Modules.Identity;

public sealed class AccountSearchAccess(HawalekDbContext context) : IAccountSearchAccess
{
    public IQueryable<Guid> ActiveMerchantUserIds => context.Set<ApplicationUser>().AsNoTracking()
        .Where(value => value.AccountType == AccountType.Merchant && value.EmailConfirmed && value.AccessStatus == AccountAccessStatus.Active)
        .Select(value => value.Id);
}
