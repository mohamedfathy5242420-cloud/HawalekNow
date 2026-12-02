using HawalekNow.Application.Modules.Merchants.Abstractions;
using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using Microsoft.Extensions.DependencyInjection;

using static HawalekNow.IntegrationTests.FoundationMerchantPorts;

namespace HawalekNow.IntegrationTests.Fixtures.FoundationMerchantPorts;

internal sealed class UnusedReview : IMerchantReviewService
{
    public Task<Result<MerchantReviewDto>> ReviewAsync(Guid actorId, Guid id, MerchantReviewAction action, MerchantReviewWrite value, CancellationToken cancellationToken) => throw Unused();
    public Task<Result<MerchantReviewDto>> ResubmitAsync(Guid actorId, string rowVersion, CancellationToken cancellationToken) => throw Unused();
    public Task<Result<MerchantReviewDto>> OwnAsync(Guid actorId, CancellationToken cancellationToken) => throw Unused();
    public Task<Result<MerchantPage<MerchantReviewDto>>> ListAsync(Guid actorId, string? status, int page, int pageSize, CancellationToken cancellationToken) => throw Unused();
    public Task<Result<MerchantPage<MerchantAuditDto>>> AuditAsync(Guid actorId, Guid id, int page, int pageSize, CancellationToken cancellationToken) => throw Unused();
}
