using HawalekNow.Application.Modules.Identity.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Identity.Features.Accounts.MyCustomerIdentity;

public sealed record MyCustomerIdentityQuery(Guid UserId) : IRequest<Result<CustomerIdentityInfo>>;
