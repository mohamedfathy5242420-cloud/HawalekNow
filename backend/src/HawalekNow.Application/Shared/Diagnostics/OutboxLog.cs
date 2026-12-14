namespace HawalekNow.Application.Shared.Diagnostics;

public static class OutboxLog
{
    public const string Started = "Outbox {MessageId} attempt {Attempt} started";
    public const string Finished = "Outbox {MessageId} attempt {Attempt} finished {Outcome} {FailureCode} in {ElapsedMilliseconds} ms";
}
