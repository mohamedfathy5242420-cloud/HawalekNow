using HawalekNow.Application.Modules.Analytics.Abstractions;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Analytics.Features.Interactions.CaptureInteraction;

public sealed class CaptureInteractionHandler(IAnalyticsCapture capture) : IRequestHandler<CaptureInteractionCommand, Result>
{
    public Task<Result> Handle(CaptureInteractionCommand request, CancellationToken cancellationToken) =>
        capture.CaptureAsync(request.Actor, request.Value, cancellationToken);
}
