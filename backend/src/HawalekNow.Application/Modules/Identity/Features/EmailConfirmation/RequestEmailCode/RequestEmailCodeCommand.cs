using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Identity.Features.EmailConfirmation.RequestEmailCode;

public sealed record RequestEmailCodeCommand(string AccountType, string Email) : IRequest<Result>;
