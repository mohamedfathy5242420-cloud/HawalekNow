using HawalekNow.Application.Shared.Operations.Models;

namespace HawalekNow.Application.Shared.Operations;

public interface IJobOperations
{
    Task<JobOperationalCounts> CountsAsync(CancellationToken cancellationToken);
}
