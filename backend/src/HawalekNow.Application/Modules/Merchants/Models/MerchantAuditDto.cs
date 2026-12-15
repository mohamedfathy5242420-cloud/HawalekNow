
namespace HawalekNow.Application.Modules.Merchants.Models;

public sealed record MerchantAuditDto(
    Guid Id,
    Guid ActorId,
    string Operation,
    Guid TargetId,
    string? Reason,
    DateTimeOffset OccurredAt,
    string? PreviousState,
    string? CurrentState,
    IReadOnlyDictionary<string, string?>? PreviousValues = null,
    IReadOnlyDictionary<string, string?>? CurrentValues = null);
