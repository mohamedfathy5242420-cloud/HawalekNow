using HawalekNow.Application.Modules.Identity.Models;
using HawalekNow.Application.Shared.Results;

namespace HawalekNow.Application.Modules.Identity.Abstractions;

public interface IAccountRegistration
{
    Task<Result> RegisterCustomerAsync(RegistrationDetails details, CancellationToken cancellationToken);
    Task<Result> RegisterMerchantAsync(RegistrationDetails details, CancellationToken cancellationToken);
}
