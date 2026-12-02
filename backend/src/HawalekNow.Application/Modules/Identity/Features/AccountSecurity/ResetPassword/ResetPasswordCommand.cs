using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Identity.Features.AccountSecurity.ResetPassword;

public sealed record ResetPasswordCommand(
    string AccountType,
    string Email,
    string Code,
    string NewPassword)
    : IRequest<Result>;
