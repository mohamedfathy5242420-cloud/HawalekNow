
namespace HawalekNow.Application.Modules.Identity.Models;

public sealed record AccountSessionInfo(
    Guid Id,
    DateTimeOffset CreatedAt,
    DateTimeOffset LastRefreshedAt,
    DateTimeOffset ExpiresAt,
    DateTimeOffset AbsoluteExpiresAt,
    DateTimeOffset? RevokedAt,
    bool IsCurrent);
