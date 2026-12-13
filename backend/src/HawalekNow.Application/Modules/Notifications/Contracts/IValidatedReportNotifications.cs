namespace HawalekNow.Application.Modules.Notifications.Contracts;

public interface IValidatedReportNotifications
{
    Task AddInsideTransactionAsync(Guid reportId, Guid merchantUserId, Guid targetId, string targetKind, CancellationToken cancellationToken);
}
