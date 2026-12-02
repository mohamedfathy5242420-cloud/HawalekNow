using HawalekNow.Application.Modules.Identity.Abstractions;
using HawalekNow.Application.Modules.Identity.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Identity.Features.Accounts.MyCustomerIdentity;

public sealed class MyCustomerIdentityHandler(IIdentityAccountQueries queries)
    : IRequestHandler<MyCustomerIdentityQuery, Result<CustomerIdentityInfo>>
{
    public async Task<Result<CustomerIdentityInfo>> Handle(
        MyCustomerIdentityQuery request,
        CancellationToken cancellationToken) =>
        await queries.CustomerIdentityAsync(
            request.UserId,
            cancellationToken) is { } value
            ? Result<CustomerIdentityInfo>.Success(value)
            : Result<CustomerIdentityInfo>.Failure(new(ErrorKind.NotFound));
}
