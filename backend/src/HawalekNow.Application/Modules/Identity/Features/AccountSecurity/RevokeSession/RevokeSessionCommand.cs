using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Identity.Features.AccountSecurity.RevokeSession;

public sealed record RevokeSessionCommand(Guid UserId, Guid SessionId) : IRequest<Result>;
