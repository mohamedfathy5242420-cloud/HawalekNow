using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Identity.Features.Registration.RegisterMerchant;

public sealed record RegisterMerchantCommand(
    string Username,
    string Email,
    string Password,
    bool AcceptTerms)
    : IRequest<Result>;
