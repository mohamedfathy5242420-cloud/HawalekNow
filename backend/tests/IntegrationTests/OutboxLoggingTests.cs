using HawalekNow.Api.Shared.Diagnostics;
using HawalekNow.Application.Shared.Diagnostics;
using HawalekNow.Infrastructure.Shared.Messaging;
using HawalekNow.IntegrationTests.Fixtures.Pipeline;
using Serilog;

namespace HawalekNow.IntegrationTests;

public sealed class OutboxLoggingTests
{
    [Fact]
    public void Only_the_fixed_outbox_schema_and_bounded_typed_values_reach_the_sink()
    {
        var sink = new EventSink();
        using var root = new LoggerConfiguration().ConfigureSafePipelineLogging().WriteTo.Sink(sink).CreateLogger();
        var logger = root.ForContext<OutboxPump>().ForContext("CorrelationId", "trace-safe");
        var id = Guid.NewGuid();
        logger.Information(OutboxLog.Started, id, 1);
        foreach (var outcome in new[] { "Completed", "Suppressed", "Retry", "DeadLetter", "LeaseLost", "Canceled", "Failed" })
            logger.Information(OutboxLog.Finished, id, 10, outcome, "none", 12.5);
        Assert.Equal(8, sink.Events.Length);
        logger.Information(OutboxLog.Started, Guid.Empty, 1);
        logger.Information(OutboxLog.Started, id, 0);
        logger.Information(OutboxLog.Started, id, 11);
        logger.Information(OutboxLog.Started, id.ToString(), 1);
        logger.Information(OutboxLog.Finished, id, 1, "private-outcome", "none", 1.0);
        logger.Information(OutboxLog.Finished, id, 1, "Failed", "private-error", 1.0);
        logger.Information(OutboxLog.Finished, id, 1, "Failed", "delivery.failed", double.NaN);
        logger.Information(OutboxLog.Finished, id, 1, "Failed", "delivery.failed", -1.0);
        logger.ForContext("ProtectedPayload", "private-payload").Information(OutboxLog.Started, id, 1);
        logger.ForContext("Authorization", "private-token").Information(OutboxLog.Started, id, 1);
        logger.Error(new InvalidOperationException("private-exception"), OutboxLog.Started, id, 1);
        root.ForContext("SourceContext", "other.source").ForContext("CorrelationId", "trace-safe").Information(OutboxLog.Started, id, 1);
        root.ForContext<OutboxPump>().ForContext("CorrelationId", "private invalid header").Information(OutboxLog.Started, id, 1);
        Assert.Equal(8, sink.Events.Length);
        Assert.All(sink.Events, entry => Assert.Null(entry.Exception));
        Assert.DoesNotContain("private-", string.Join('\n', sink.Events.Select(entry => entry.RenderMessage() + string.Join(';', entry.Properties))));
    }
}
