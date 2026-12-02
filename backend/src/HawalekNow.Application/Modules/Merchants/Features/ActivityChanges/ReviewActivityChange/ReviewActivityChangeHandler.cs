using HawalekNow.Application.Modules.Merchants.Abstractions;
using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.ActivityChanges.ReviewActivityChange;

public sealed class ReviewActivityChangeHandler(IActivityChangeService service)
    : IRequestHandler<ReviewActivityChangeCommand, Result<ActivityChangeDto>>
{
    public Task<Result<ActivityChangeDto>> Handle(
        ReviewActivityChangeCommand request,
        CancellationToken cancellationToken) =>
        service.ReviewAsync(
            request.ActorId,
            request.Id,
            request.Approve,
            request.Value,
            cancellationToken);
}
