using System.Text.Json.Serialization;

namespace HawalekNow.Application.Modules.Analytics.Models;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record AnalyticsWrite(Guid EventId, string EventType, string TargetType, Guid TargetId);
