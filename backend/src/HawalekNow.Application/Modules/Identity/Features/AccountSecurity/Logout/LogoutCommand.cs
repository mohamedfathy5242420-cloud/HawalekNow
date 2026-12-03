using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Identity.Features.AccountSecurity.Logout;

public sealed record LogoutCommand(string? RefreshCredential) : IRequest<Result>;
