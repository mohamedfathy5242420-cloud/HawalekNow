using HawalekNow.Application.Modules.Identity.Models;
using HawalekNow.Application.Shared.Operations.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Identity.Features.Operations.GetAdminOperations;

public sealed record GetAdminOperationsQuery(Guid ActorId) : IRequest<Result<AdminOperationsDto>>;
