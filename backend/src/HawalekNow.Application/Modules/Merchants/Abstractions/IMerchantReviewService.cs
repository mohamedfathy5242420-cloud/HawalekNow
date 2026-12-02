using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;

namespace HawalekNow.Application.Modules.Merchants.Abstractions;

public interface IMerchantReviewService
{
    Task<Result<MerchantReviewDto>> ReviewAsync(
        Guid actorId,
        Guid id,
        MerchantReviewAction action,
        MerchantReviewWrite value,
        CancellationToken cancellationToken);
    Task<Result<MerchantReviewDto>> ResubmitAsync(Guid actorId, string rowVersion, CancellationToken cancellationToken);
    Task<Result<MerchantReviewDto>> OwnAsync(Guid actorId, CancellationToken cancellationToken);
    Task<Result<MerchantPage<MerchantReviewDto>>> ListAsync(
        Guid actorId,
        string? status,
        int page,
        int pageSize,
        CancellationToken cancellationToken);
    Task<Result<MerchantPage<MerchantAuditDto>>> AuditAsync(
        Guid actorId,
        Guid id,
        int page,
        int pageSize,
        CancellationToken cancellationToken);
}
