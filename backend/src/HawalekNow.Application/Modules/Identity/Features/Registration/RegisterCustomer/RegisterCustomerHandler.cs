using HawalekNow.Application.Modules.Identity.Abstractions;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Identity.Features.Registration.RegisterCustomer;

public sealed class RegisterCustomerHandler(IAccountRegistration registration)
    : IRequestHandler<RegisterCustomerCommand, Result>
{
    public Task<Result> Handle(
        RegisterCustomerCommand request,
        CancellationToken cancellationToken) =>
        registration.RegisterCustomerAsync(
            new(
                request.Username,
                request.Email,
                request.Password,
                request.AcceptTerms),
            cancellationToken);
}
