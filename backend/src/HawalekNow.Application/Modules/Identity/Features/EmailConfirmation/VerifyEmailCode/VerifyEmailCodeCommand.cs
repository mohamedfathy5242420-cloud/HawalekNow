using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Identity.Features.EmailConfirmation.VerifyEmailCode;

public sealed record VerifyEmailCodeCommand(string AccountType, string Email, string Code) : IRequest<Result>;
