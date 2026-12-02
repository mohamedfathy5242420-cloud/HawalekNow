using HawalekNow.Application.Modules.Merchants.Abstractions;
using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using Microsoft.Extensions.DependencyInjection;

using static HawalekNow.IntegrationTests.FoundationMerchantPorts;

namespace HawalekNow.IntegrationTests.Fixtures.FoundationMerchantPorts;

internal sealed class UnusedStore : IStoreService
{
    public Task<Result<StoreDto>> CreateAsync(Guid actorId, StoreCreateWrite value, CancellationToken cancellationToken) => throw Unused();
    public Task<Result<StoreDto>> UpdateAsync(Guid actorId, Guid id, StoreUpdateWrite value, CancellationToken cancellationToken) => throw Unused();
    public Task<Result<StoreDto>> OwnAsync(Guid actorId, CancellationToken cancellationToken) => throw Unused();
    public Task<Result<PublicStoreDto>> PublicAsync(Guid id, CancellationToken cancellationToken) => throw Unused();
    public Task<Result<StoreDto>> ChangeLogoAsync(Guid actorId, Guid id, string rowVersion, Stream? content, CancellationToken cancellationToken) => throw Unused();
    public Task<Result<byte[]>> ReadLogoAsync(Guid? actorId, Guid id, CancellationToken cancellationToken) => throw Unused();
}
