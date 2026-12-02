using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.MerchantReviews.ResubmitMerchant;

public sealed record ResubmitMerchantCommand(Guid ActorId, string RowVersion) : IRequest<Result<MerchantReviewDto>>;
