using HawalekNow.Application.Modules.Identity.Abstractions;
using HawalekNow.Application.Modules.Identity.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Identity.Features.Accounts.MySessions;

public sealed class MySessionsHandler(IIdentityAccountQueries queries)
    : IRequestHandler<MySessionsQuery, Result<IReadOnlyList<AccountSessionInfo>>>
{
    public async Task<Result<IReadOnlyList<AccountSessionInfo>>> Handle(
        MySessionsQuery request,
        CancellationToken cancellationToken) =>
        Result<IReadOnlyList<AccountSessionInfo>>.Success(await queries.SessionsAsync(
                request.UserId,
                request.CurrentSessionId,
                cancellationToken));
}
