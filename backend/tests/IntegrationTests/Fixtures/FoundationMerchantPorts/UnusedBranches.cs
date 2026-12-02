using HawalekNow.Application.Modules.Merchants.Abstractions;
using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using Microsoft.Extensions.DependencyInjection;

using static HawalekNow.IntegrationTests.FoundationMerchantPorts;

namespace HawalekNow.IntegrationTests.Fixtures.FoundationMerchantPorts;

internal sealed class UnusedBranches : IBranchService
{
    public Task<Result<BranchDto>> CreateAsync(Guid actorId, Guid storeId, BranchWrite value, CancellationToken cancellationToken) => throw Unused();
    public Task<Result<BranchDto>> UpdateAsync(Guid actorId, Guid storeId, Guid id, BranchUpdateWrite value, CancellationToken cancellationToken) => throw Unused();
    public Task<Result<MerchantPage<BranchDto>>> OwnListAsync(Guid actorId, Guid storeId, int page, int pageSize, CancellationToken cancellationToken) => throw Unused();
    public Task<Result<MerchantPage<PublicBranchDto>>> PublicListAsync(Guid storeId, int page, int pageSize, CancellationToken cancellationToken) => throw Unused();
    public Task<Result<PublicBranchDto>> PublicAsync(Guid id, CancellationToken cancellationToken) => throw Unused();
}
