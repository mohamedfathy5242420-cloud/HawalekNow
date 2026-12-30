using HawalekNow.Application.Modules.Merchants.Abstractions;
using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;

using static HawalekNow.IntegrationTests.FoundationMerchantPorts;

namespace HawalekNow.IntegrationTests.Fixtures.FoundationMerchantPorts;

internal sealed class UnusedStoreDirectory : IPublicStoreDirectory
{
    public Task<Result<MerchantPage<PublicStorePageDto>>> PagesAsync(int page, int pageSize, CancellationToken cancellationToken) => throw Unused();
}
