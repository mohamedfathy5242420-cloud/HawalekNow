using HawalekNow.Application.Modules.Reports.Models;
using HawalekNow.Application.Shared.Results;

namespace HawalekNow.Application.Modules.Reports.Abstractions;

public interface IReportService
{
    Task<Result<ReportReceipt>> CreatePickupPointAsync(Guid actorId, Guid targetId, string reason, string? note, Stream? image, CancellationToken cancellationToken);
    Task<Result<ReportReceipt>> CreateProductAsync(Guid actorId, Guid targetId, string reason, string? note, Stream? image, CancellationToken cancellationToken);
}
