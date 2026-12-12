using HawalekNow.Application.Modules.Reports.Abstractions;
using HawalekNow.Application.Modules.Reports.Models;
using HawalekNow.Application.Shared.Results;

namespace HawalekNow.IntegrationTests.Fixtures.FoundationReportPorts;

internal sealed class UnusedReportReview : IReportReviewService
{
    public Task<Result<ReportPage>> ListAsync(Guid actorId, int page, int pageSize, CancellationToken cancellationToken) => throw Unused();
    public Task<Result<AdminReportDto>> GetAsync(Guid actorId, Guid id, CancellationToken cancellationToken) => throw Unused();
    public Task<Result<byte[]>> AttachmentAsync(Guid actorId, Guid id, CancellationToken cancellationToken) => throw Unused();
    public Task<Result<AdminReportDto>> ReviewAsync(Guid actorId, Guid id, string status, string rowVersion, string reason, CancellationToken cancellationToken) => throw Unused();
    private static InvalidOperationException Unused() => new("An isolated foundation test invoked a business port.");
}
