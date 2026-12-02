using HawalekNow.Application.Modules.Identity.Abstractions;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Identity.Features.Registration.RegisterMerchant;

public sealed class RegisterMerchantHandler(IAccountRegistration registration)
    : IRequestHandler<RegisterMerchantCommand, Result>
{
    public Task<Result> Handle(
        RegisterMerchantCommand request,
        CancellationToken cancellationToken) =>
        registration.RegisterMerchantAsync(
            new(
                request.Username,
                request.Email,
                request.Password,
                request.AcceptTerms),
            cancellationToken);
}
