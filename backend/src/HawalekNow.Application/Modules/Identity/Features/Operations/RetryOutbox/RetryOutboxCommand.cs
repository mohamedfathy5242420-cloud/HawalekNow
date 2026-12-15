using HawalekNow.Application.Modules.Identity.Models;
using HawalekNow.Application.Shared.Operations.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Identity.Features.Operations.RetryOutbox;

public sealed record RetryOutboxCommand(Guid ActorId, Guid MessageId, OutboxRetryWrite Value) : IRequest<Result>;
