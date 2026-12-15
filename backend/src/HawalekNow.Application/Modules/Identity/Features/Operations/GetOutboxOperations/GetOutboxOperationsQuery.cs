using HawalekNow.Application.Modules.Identity.Models;
using HawalekNow.Application.Shared.Operations.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Identity.Features.Operations.GetOutboxOperations;

public sealed record GetOutboxOperationsQuery(Guid ActorId, string? State = null, int Page = 1, int PageSize = 20) : IRequest<Result<OutboxOperationalPage>>;
