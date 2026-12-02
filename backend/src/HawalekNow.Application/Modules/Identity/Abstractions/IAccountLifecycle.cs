using HawalekNow.Application.Shared.Results;

namespace HawalekNow.Application.Modules.Identity.Abstractions;

public interface IAccountLifecycle
{
    Task<Result> DeleteAsync(Guid userId, string password, CancellationToken cancellationToken);
    Task<Result> RequestRecoveryAsync(string accountType, string email, CancellationToken cancellationToken);
    Task<Result> RecoverAsync(string accountType, string email, string code, CancellationToken cancellationToken);
}
