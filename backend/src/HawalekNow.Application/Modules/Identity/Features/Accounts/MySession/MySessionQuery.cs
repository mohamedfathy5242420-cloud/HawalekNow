using HawalekNow.Application.Modules.Identity.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Identity.Features.Accounts.MySession;

public sealed record MySessionQuery(
    Guid UserId,
    Guid SessionId,
    Guid CurrentSessionId)
    : IRequest<Result<AccountSessionInfo>>;
