using HawalekNow.Application.Modules.Identity.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Identity.Features.Accounts.MySessions;

public sealed record MySessionsQuery(
    Guid UserId,
    Guid CurrentSessionId)
    : IRequest<Result<IReadOnlyList<AccountSessionInfo>>>;
