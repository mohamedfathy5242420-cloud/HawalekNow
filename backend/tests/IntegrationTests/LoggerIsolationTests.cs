using HawalekNow.IntegrationTests.Fixtures.Pipeline;
using System.Net;
using HawalekNow.Api.Shared.Diagnostics;
using HawalekNow.Application.Shared.Diagnostics;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Serilog;
using Serilog.Events;
using Xunit.Abstractions;
using Instance = HawalekNow.IntegrationTests.Fixtures.LoggerIsolation.Instance;

namespace HawalekNow.IntegrationTests;

public sealed class LoggerIsolationTests(ITestOutputHelper output)
{
    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public async Task Independent_instances_keep_their_events_and_own_logger_lifetime(bool firstHttp, bool secondHttp)
    {
        var staticLogger = Log.Logger;
        await using var first = await Instance.StartAsync(firstHttp);
        await using var second = await Instance.StartAsync(secondHttp);
        // Both factories exist before resolving any pipeline loggers: detects late binding to the static logger.
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var firstSend = Task.Run(async () =>
        {
            await release.Task;
            await first.SendAsync("isolation-first");
        });
        var secondSend = Task.Run(async () =>
        {
            await release.Task;
            await second.SendAsync("isolation-second");
        });
        release.SetResult();
        await Task.WhenAll(firstSend, secondSend);
        output.WriteLine("First sink: {0} events, correlations: {1}", first.Sink.Events.Length, Correlations(first.Sink));
        output.WriteLine("Second sink: {0} events, correlations: {1}", second.Sink.Events.Length, Correlations(second.Sink));
        output.WriteLine("Static logger preserved: {0}", ReferenceEquals(staticLogger, Log.Logger));
        AssertEvents(first.Sink, "isolation-first", firstHttp, 1);
        AssertEvents(second.Sink, "isolation-second", secondHttp, 1);
        Assert.Same(staticLogger, Log.Logger);
        Assert.Equal(0, first.Sink.DisposeCount);
        Assert.Equal(0, second.Sink.DisposeCount);
        await first.DisposeAsync();
        Assert.Equal(1, first.Sink.DisposeCount);
        Assert.Equal(0, second.Sink.DisposeCount);
        await second.SendAsync("isolation-second");
        AssertEvents(first.Sink, "isolation-first", firstHttp, 1);
        AssertEvents(second.Sink, "isolation-second", secondHttp, 2);
        await second.DisposeAsync();
        Assert.Equal(1, second.Sink.DisposeCount);
        Assert.Equal(1, first.Sink.DisposeCount);
        Assert.Same(staticLogger, Log.Logger);
    }

    private static string Correlations(EventSink sink) => string.Join(",", sink.Events.Select(entry => ((ScalarValue)entry.Properties["CorrelationId"]).Value));
    private static void AssertEvents(EventSink sink, string correlation, bool http, int sends)
    {
        var events = sink.Events;
        Assert.Equal(sends * 3, events.Length);
        Assert.Equal(Enumerable.Range(0, sends).SelectMany(_ => new[] { PipelineLog.Started, PipelineLog.Measured, PipelineLog.Completed }), events.Select(entry => entry.MessageTemplate.Text));
        Assert.All(events, entry =>
        {
            Assert.Equal(correlation, ((ScalarValue)entry.Properties["CorrelationId"]).Value);
            Assert.Equal(http ? "ExpectedCommand" : "SampleQuery", ((ScalarValue)entry.Properties["RequestType"]).Value);
            Assert.Null(entry.Exception);
        });
    }
}
