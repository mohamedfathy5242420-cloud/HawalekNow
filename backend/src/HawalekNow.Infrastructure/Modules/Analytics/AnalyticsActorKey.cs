using System.Security.Cryptography;
using System.Text;
using HawalekNow.Application.Modules.Analytics.Models;

namespace HawalekNow.Infrastructure.Modules.Analytics;

public static class AnalyticsActorKey
{
    public static string Create(AnalyticsActor actor) => Convert.ToHexString(SHA256.HashData(
        Encoding.UTF8.GetBytes((actor.Anonymous ? "anonymous:" : "account:") + actor.Id.ToString("N"))));

    // A client may reuse an EventId after login. Persist only a receipt scoped to its actor,
    // so that identifier cannot be used later to join anonymous and registered history.
    public static Guid CreateReceipt(string actorKey, Guid eventId) => new(SHA256.HashData(
        Encoding.UTF8.GetBytes(actorKey + ":" + eventId.ToString("N"))).AsSpan(0, 16));
}
