using HawalekNow.Application.Modules.Identity.Abstractions;
using HawalekNow.Application.Modules.Identity.Models;
using HawalekNow.Application.Shared.Operations.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Identity.Features.Operations.GetAdminOperations;

public sealed class GetAdminOperationsHandler(IAdminOperations service) : IRequestHandler<GetAdminOperationsQuery, Result<AdminOperationsDto>>
{
    public Task<Result<AdminOperationsDto>> Handle(GetAdminOperationsQuery request, CancellationToken cancellationToken) =>
        service.GetAsync(request.ActorId, cancellationToken);
}
