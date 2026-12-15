using HawalekNow.Application.Modules.Identity.Abstractions;
using HawalekNow.Application.Modules.Identity.Models;
using HawalekNow.Application.Shared.Operations.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Identity.Features.Operations.GetOutboxOperations;

public sealed class GetOutboxOperationsHandler(IAdminOperations service) : IRequestHandler<GetOutboxOperationsQuery, Result<OutboxOperationalPage>>
{
    public Task<Result<OutboxOperationalPage>> Handle(GetOutboxOperationsQuery request, CancellationToken cancellationToken) =>
        service.OutboxAsync(request.ActorId, request.State, request.Page, request.PageSize, cancellationToken);
}
