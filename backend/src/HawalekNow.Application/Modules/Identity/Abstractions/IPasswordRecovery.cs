using HawalekNow.Application.Shared.Results;

namespace HawalekNow.Application.Modules.Identity.Abstractions;

public interface IPasswordRecovery
{
    Task<Result> RequestAsync(string accountType, string email, CancellationToken cancellationToken);
    Task<Result> ResetAsync(
        string accountType,
        string email,
        string code,
        string newPassword,
        CancellationToken cancellationToken);
}
