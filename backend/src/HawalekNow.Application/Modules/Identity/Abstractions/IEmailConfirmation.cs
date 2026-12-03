using HawalekNow.Application.Shared.Results;

namespace HawalekNow.Application.Modules.Identity.Abstractions;

public interface IEmailConfirmation
{
    Task<Result> RequestAsync(string accountType, string email, CancellationToken cancellationToken);
    Task<Result> VerifyAsync(string accountType, string email, string code, CancellationToken cancellationToken);
}
