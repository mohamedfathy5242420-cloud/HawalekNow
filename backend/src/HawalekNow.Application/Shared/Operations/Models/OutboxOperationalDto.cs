namespace HawalekNow.Application.Shared.Operations.Models;

public sealed record OutboxOperationalDto(Guid Id, string Kind, string State, int Attempts, int RecoveryAttempts,
    DateTimeOffset CreatedAt, DateTimeOffset NextAttemptAt, DateTimeOffset? LeaseUntil, string? FailureCode, string RowVersion,
    bool SupportsRecovery = false);
