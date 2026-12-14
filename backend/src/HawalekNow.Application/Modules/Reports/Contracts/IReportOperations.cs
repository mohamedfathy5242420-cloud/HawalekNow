namespace HawalekNow.Application.Modules.Reports.Contracts;

public interface IReportOperations
{
    Task<IReadOnlyDictionary<string, long>> CountsAsync(CancellationToken cancellationToken);
}
