using HawalekNow.Application.Modules.Identity.Abstractions;
using HawalekNow.Application.Modules.Identity.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Identity.Features.Accounts.MySession;

public sealed class MySessionHandler(IIdentityAccountQueries queries)
    : IRequestHandler<MySessionQuery, Result<AccountSessionInfo>>
{
    public async Task<Result<AccountSessionInfo>> Handle(
        MySessionQuery request,
        CancellationToken cancellationToken) =>
        await queries.SessionAsync(
            request.UserId,
            request.SessionId,
            request.CurrentSessionId,
            cancellationToken) is { } value
            ? Result<AccountSessionInfo>.Success(value)
            : Result<AccountSessionInfo>.Failure(new(ErrorKind.NotFound));
}
