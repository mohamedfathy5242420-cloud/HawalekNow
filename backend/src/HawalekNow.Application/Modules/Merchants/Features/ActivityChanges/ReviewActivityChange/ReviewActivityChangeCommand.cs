using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.ActivityChanges.ReviewActivityChange;

public sealed record ReviewActivityChangeCommand(
    Guid ActorId,
    Guid Id,
    bool Approve,
    ActivityChangeReviewWrite Value)
    : IRequest<Result<ActivityChangeDto>>;
