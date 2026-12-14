using HawalekNow.Application.Shared.Diagnostics;
using Serilog.Core;
using Serilog.Events;

namespace HawalekNow.Api.Shared.Diagnostics;

// Fixed pipeline and outbox schemas only. Never admit arbitrary properties or exceptions.
public sealed class SafePipelineLogFilter : ILogEventFilter
{
    public bool IsEnabled(LogEvent logEvent)
    {
        if (logEvent.Exception is not null) return false;
        var template = logEvent.MessageTemplate.Text;
        if (template is OutboxLog.Started or OutboxLog.Finished)
            return Outbox(logEvent);
        if (template is not (PipelineLog.Started or PipelineLog.Completed or PipelineLog.Measured)) return false;
        string[] required = template switch
        {
            PipelineLog.Completed => ["SourceContext", "RequestType", "CorrelationId", "Outcome"],
            PipelineLog.Measured => ["SourceContext", "RequestType", "CorrelationId", "ElapsedMilliseconds"],
            _ => ["SourceContext", "RequestType", "CorrelationId"]
        };
        if (!logEvent.Properties.Keys.Order().SequenceEqual(required.Order())) return false;
        if (!TryString(logEvent, "SourceContext", out var source) ||
            !source.StartsWith("HawalekNow.Application.Shared.Behaviors.", StringComparison.Ordinal)) return false;
        if (!TryString(logEvent, "CorrelationId", out var correlation) || !CorrelationContext.IsValid(correlation)) return false;
        if (!TryString(logEvent, "RequestType", out var requestType) || requestType.Length is < 1 or > 200 ||
            requestType.Any(character => !(char.IsAsciiLetterOrDigit(character) || character is '_' or '`'))) return false;
        if (template == PipelineLog.Completed && (!TryString(logEvent, "Outcome", out var outcome) ||
            outcome is not ("Succeeded" or "Failed" or "Canceled"))) return false;
        if (template == PipelineLog.Measured && (!logEvent.Properties.TryGetValue("ElapsedMilliseconds", out var elapsed) ||
            elapsed is not ScalarValue { Value: double milliseconds } || !double.IsFinite(milliseconds) || milliseconds < 0)) return false;
        return true;
    }

    private static bool Outbox(LogEvent entry)
    {
        var finished = entry.MessageTemplate.Text == OutboxLog.Finished;
        string[] required = finished
            ? ["SourceContext", "CorrelationId", "MessageId", "Attempt", "Outcome", "FailureCode", "ElapsedMilliseconds"]
            : ["SourceContext", "CorrelationId", "MessageId", "Attempt"];
        if (entry.Level != LogEventLevel.Information || !entry.Properties.Keys.Order().SequenceEqual(required.Order()) ||
            !TryString(entry, "SourceContext", out var source) || source != "HawalekNow.Infrastructure.Shared.Messaging.OutboxPump" ||
            !TryString(entry, "CorrelationId", out var correlation) || !CorrelationContext.IsValid(correlation) ||
            !entry.Properties.TryGetValue("MessageId", out var id) || id is not ScalarValue { Value: Guid messageId } || messageId == Guid.Empty ||
            !entry.Properties.TryGetValue("Attempt", out var attempt) || attempt is not ScalarValue { Value: int number } || number is < 1 or > 10)
            return false;
        return !finished || TryString(entry, "Outcome", out var outcome) &&
            outcome is "Completed" or "Suppressed" or "Retry" or "DeadLetter" or "LeaseLost" or "Canceled" or "Failed" &&
            TryString(entry, "FailureCode", out var code) && code is "none" or "message.invalid" or "delivery.failed" or "delivery.exhausted" &&
            entry.Properties.TryGetValue("ElapsedMilliseconds", out var elapsed) &&
            elapsed is ScalarValue { Value: double milliseconds } && double.IsFinite(milliseconds) && milliseconds >= 0;
    }

    private static bool TryString(LogEvent logEvent, string name, out string value)
    {
        value = logEvent.Properties.TryGetValue(name, out var property) && property is ScalarValue { Value: string text }
            ? text : "";
        return value.Length > 0;
    }
}
