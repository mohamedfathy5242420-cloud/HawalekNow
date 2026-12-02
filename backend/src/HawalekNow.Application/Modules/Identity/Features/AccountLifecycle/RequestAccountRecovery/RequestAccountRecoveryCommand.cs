using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Identity.Features.AccountLifecycle.RequestAccountRecovery;

public sealed record RequestAccountRecoveryCommand(string AccountType, string Email) : IRequest<Result>;
