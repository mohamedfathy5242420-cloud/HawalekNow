using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Identity.Features.Registration.RegisterCustomer;

public sealed record RegisterCustomerCommand(
    string Username,
    string Email,
    string Password,
    bool AcceptTerms)
    : IRequest<Result>;
