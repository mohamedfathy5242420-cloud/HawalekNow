using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Identity.Features.AccountLifecycle.RecoverAccount;

public sealed record RecoverAccountCommand(string AccountType, string Email, string Code) : IRequest<Result>;
