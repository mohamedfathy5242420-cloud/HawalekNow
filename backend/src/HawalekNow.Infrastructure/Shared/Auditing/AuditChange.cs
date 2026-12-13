namespace HawalekNow.Infrastructure.Shared.Auditing;

public sealed record AuditChange(string TargetKind, Guid TargetId, string Operation,
    IReadOnlyDictionary<string, string?> Previous, IReadOnlyDictionary<string, string?> Current);
