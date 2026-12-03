using HawalekNow.Application.Modules.Merchants.Abstractions;
using HawalekNow.Application.Modules.Merchants.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Merchants.Features.ActivityChanges.RequestActivityChange;

public sealed class RequestActivityChangeHandler(IActivityChangeService service)
    : IRequestHandler<RequestActivityChangeCommand, Result<ActivityChangeDto>>
{
    public Task<Result<ActivityChangeDto>> Handle(
        RequestActivityChangeCommand request,
        CancellationToken cancellationToken) =>
        service.RequestAsync(
            request.ActorId,
            request.StoreId,
            request.Value,
            cancellationToken);
}
