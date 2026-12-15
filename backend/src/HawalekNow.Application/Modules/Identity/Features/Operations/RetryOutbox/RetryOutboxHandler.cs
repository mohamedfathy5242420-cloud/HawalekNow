using HawalekNow.Application.Modules.Identity.Abstractions;
using HawalekNow.Application.Modules.Identity.Models;
using HawalekNow.Application.Shared.Operations.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Identity.Features.Operations.RetryOutbox;

public sealed class RetryOutboxHandler(IAdminOperations service) : IRequestHandler<RetryOutboxCommand, Result>
{
    public Task<Result> Handle(RetryOutboxCommand request, CancellationToken cancellationToken) =>
        service.RetryAsync(request.ActorId, request.MessageId, request.Value, cancellationToken);
}
