using HawalekNow.Application.Modules.Reports.Abstractions;
using HawalekNow.Application.Modules.Reports.Models;
using HawalekNow.Application.Shared.Results;

namespace HawalekNow.IntegrationTests.Fixtures.FoundationReportPorts;

internal sealed class UnusedReports : IReportService
{
    public Task<Result<ReportReceipt>> CreatePickupPointAsync(Guid actorId, Guid targetId, string reason,
        string? note, Stream? image, CancellationToken cancellationToken) => throw new InvalidOperationException("An isolated foundation test invoked a business port.");
    public Task<Result<ReportReceipt>> CreateProductAsync(Guid actorId, Guid targetId, string reason,
        string? note, Stream? image, CancellationToken cancellationToken) => throw new InvalidOperationException("An isolated foundation test invoked a business port.");
}
