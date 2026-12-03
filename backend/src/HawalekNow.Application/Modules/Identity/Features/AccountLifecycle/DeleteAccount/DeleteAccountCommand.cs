using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Identity.Features.AccountLifecycle.DeleteAccount;

public sealed record DeleteAccountCommand(Guid UserId, string Password) : IRequest<Result>;
