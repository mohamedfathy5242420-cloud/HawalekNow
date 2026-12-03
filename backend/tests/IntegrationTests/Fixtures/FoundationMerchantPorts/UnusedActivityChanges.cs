using HawalekNow.Application.Modules.Merchants.Abstractions;
using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using Microsoft.Extensions.DependencyInjection;

using static HawalekNow.IntegrationTests.FoundationMerchantPorts;

namespace HawalekNow.IntegrationTests.Fixtures.FoundationMerchantPorts;

internal sealed class UnusedActivityChanges : IActivityChangeService
{
    public Task<Result<ActivityChangeDto>> RequestAsync(Guid actorId, Guid storeId, ActivityChangeWrite value, CancellationToken cancellationToken) => throw Unused();
    public Task<Result<ActivityChangeDto>> ReviewAsync(Guid actorId, Guid id, bool approve, ActivityChangeReviewWrite value, CancellationToken cancellationToken) => throw Unused();
    public Task<Result<MerchantPage<ActivityChangeDto>>> OwnListAsync(Guid actorId, Guid storeId, int page, int pageSize, CancellationToken cancellationToken) => throw Unused();
    public Task<Result<MerchantPage<ActivityChangeDto>>> AdminListAsync(Guid actorId, string? status, int page, int pageSize, CancellationToken cancellationToken) => throw Unused();
}
