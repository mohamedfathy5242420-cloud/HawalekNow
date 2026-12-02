
namespace HawalekNow.Application.Modules.Catalog.Models;

public sealed record ProductAuditDto(
    Guid Id,
    Guid ActorId,
    string Operation,
    Guid TargetId,
    string? Reason,
    DateTimeOffset OccurredAt,
    string? PreviousState,
    string? CurrentState);
