using System.Text.Json.Serialization;

namespace HawalekNow.Application.Modules.Identity.Models;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record OutboxRetryWrite(string RowVersion, string Reason);
