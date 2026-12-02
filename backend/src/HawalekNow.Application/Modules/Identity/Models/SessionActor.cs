
namespace HawalekNow.Application.Modules.Identity.Models;

public sealed record SessionActor(Guid UserId, Guid SessionId, string AccountType, bool EmailConfirmed);
