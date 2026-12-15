using HawalekNow.Application.Modules.Analytics.Models;
using HawalekNow.Application.Shared.Results;

namespace HawalekNow.Application.Modules.Analytics.Abstractions;

public interface IAnalyticsCapture
{
    Task<Result> CaptureAsync(AnalyticsActor actor, AnalyticsWrite value, CancellationToken cancellationToken);
}
