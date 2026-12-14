namespace HawalekNow.Application.Shared.Operations.Models;

public sealed record JobOperationalCounts(bool Initialized, long Enqueued = 0, long Processing = 0,
    long Failed = 0, long Scheduled = 0, long Succeeded = 0, long Servers = 0);
