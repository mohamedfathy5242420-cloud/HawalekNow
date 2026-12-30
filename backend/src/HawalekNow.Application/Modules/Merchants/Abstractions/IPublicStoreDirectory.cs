using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;

namespace HawalekNow.Application.Modules.Merchants.Abstractions;

// Lists only stores whose public page is currently available.
public interface IPublicStoreDirectory
{
    Task<Result<MerchantPage<PublicStorePageDto>>> PagesAsync(int page, int pageSize, CancellationToken cancellationToken);
}
