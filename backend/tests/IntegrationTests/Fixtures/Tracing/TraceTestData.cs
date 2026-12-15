using HawalekNow.Infrastructure.Shared.Messaging;
using HawalekNow.IntegrationTests.Fixtures.Pipeline;
using Microsoft.EntityFrameworkCore;
using Serilog.Events;

namespace HawalekNow.IntegrationTests.Fixtures.Tracing;

public static class TraceTestData
{
    public static async Task<OutboxMessage> WaitAsync(SqlDatabase database, Guid id, Func<OutboxMessage, bool> predicate)
    {
        var deadline = DateTimeOffset.UtcNow.AddSeconds(30);
        while (DateTimeOffset.UtcNow < deadline)
        {
            await using var read = database.CreateContext();
            var message = await read.Set<OutboxMessage>().AsNoTracking().SingleOrDefaultAsync(value => value.Id == id);
            if (message is not null && predicate(message))
                return message;
            await Task.Delay(100);
        }
        throw new TimeoutException("Owned worker did not reach the expected message state.");
    }

    public static async Task WaitLogAsync(EventSink sink, Guid id, string outcome)
    {
        var deadline = DateTimeOffset.UtcNow.AddSeconds(5);
        while (DateTimeOffset.UtcNow < deadline)
        {
            if (sink.Events.Any(entry => Equals(Scalar(entry, "MessageId"), id) && Equals(Scalar(entry, "Outcome"), outcome)))
                return;
            await Task.Delay(25);
        }
        throw new TimeoutException("Owned worker did not emit the expected safe event.");
    }

    public static object? Scalar(LogEvent entry, string name) => entry.Properties.TryGetValue(name, out var property)
        && property is ScalarValue scalar ? scalar.Value : null;

    public static void Redacted(EventSink sink, params string[] secrets)
    {
        var rendered = string.Join('\n', sink.Events.Select(entry => entry.RenderMessage() + string.Join(';', entry.Properties)));
        foreach (var secret in secrets)
            Assert.DoesNotContain(secret, rendered, StringComparison.OrdinalIgnoreCase);
        Assert.All(sink.Events, entry => Assert.Null(entry.Exception));
    }
}
