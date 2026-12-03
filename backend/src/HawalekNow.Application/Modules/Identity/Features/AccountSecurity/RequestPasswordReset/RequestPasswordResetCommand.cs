using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Identity.Features.AccountSecurity.RequestPasswordReset;

public sealed record RequestPasswordResetCommand(string AccountType, string Email) : IRequest<Result>;
