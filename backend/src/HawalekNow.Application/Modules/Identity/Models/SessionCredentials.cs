using System.Text.Json.Serialization;

namespace HawalekNow.Application.Modules.Identity.Models;
// Internal transport to the cookie boundary. It must never become a JSON response or log payload.
public sealed class SessionCredentials(
    string accessToken,
    string refreshToken,
    DateTimeOffset accessExpiresAt,
    DateTimeOffset refreshExpiresAt)
{
    [JsonIgnore]
    public string AccessToken { get; } = accessToken;

    [JsonIgnore]
    public string RefreshToken { get; } = refreshToken;

    [JsonIgnore]
    public DateTimeOffset AccessExpiresAt { get; } = accessExpiresAt;

    [JsonIgnore]
    public DateTimeOffset RefreshExpiresAt { get; } = refreshExpiresAt;

    public override string ToString() => "[redacted session credentials]";
}
