using HawalekNow.Application.Modules.Analytics.Models;
using HawalekNow.Application.Shared.Results;
using MediatR;

namespace HawalekNow.Application.Modules.Analytics.Features.Interactions.CaptureInteraction;

public sealed record CaptureInteractionCommand(AnalyticsActor Actor, AnalyticsWrite Value) : IRequest<Result>;
