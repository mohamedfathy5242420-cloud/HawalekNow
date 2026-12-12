using HawalekNow.Application.Modules.Reports.Models;
using HawalekNow.Application.Shared.Results;

namespace HawalekNow.Application.Modules.Reports.Abstractions;

public interface IReportReviewService
{
    Task<Result<ReportPage>> ListAsync(Guid actorId, int page, int pageSize, CancellationToken cancellationToken);
    Task<Result<AdminReportDto>> GetAsync(Guid actorId, Guid id, CancellationToken cancellationToken);
    Task<Result<byte[]>> AttachmentAsync(Guid actorId, Guid id, CancellationToken cancellationToken);
    Task<Result<AdminReportDto>> ReviewAsync(Guid actorId, Guid id, string status, string rowVersion, string reason, CancellationToken cancellationToken);
}
