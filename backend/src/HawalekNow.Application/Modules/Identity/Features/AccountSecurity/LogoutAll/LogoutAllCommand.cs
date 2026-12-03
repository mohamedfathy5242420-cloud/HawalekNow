using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Identity.Features.AccountSecurity.LogoutAll;

public sealed record LogoutAllCommand(Guid UserId) : IRequest<Result>;
