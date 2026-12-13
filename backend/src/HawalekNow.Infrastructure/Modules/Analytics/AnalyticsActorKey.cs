using System.Security.Cryptography;
using System.Text;
using HawalekNow.Application.Modules.Analytics.Models;

namespace HawalekNow.Infrastructure.Modules.Analytics;

public static class AnalyticsActorKey
{
    public static string Create(AnalyticsActor actor) => Convert.ToHexString(SHA256.HashData(
        Encoding.UTF8.GetBytes((actor.Anonymous ? "anonymous:" : "account:") + actor.Id.ToString("N"))));
}
