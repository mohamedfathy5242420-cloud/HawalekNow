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

namespace HawalekNow.IntegrationTests.Fixtures.LoggerIsolation;

internal sealed class Instance(EventSink sink, Func<string, Task> send, Func<ValueTask> dispose) : IAsyncDisposable
{
    private bool disposed;
    public EventSink Sink { get; } = sink;

    public Task SendAsync(string correlation) => send(correlation);
    public static async Task<Instance> StartAsync(bool http)
    {
        if (http)
        {
            var (app, client, sink) = await ApiErrorTests.StartAsync();
            return new Instance(sink, async correlation =>
            {
                using var request = new HttpRequestMessage(HttpMethod.Get, "/probe/result/NotFound");
                request.Headers.Add(CorrelationIdMiddleware.HeaderName, correlation);
                using var response = await client.SendAsync(request);
                Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
                Assert.Equal(correlation, response.Headers.GetValues(CorrelationIdMiddleware.HeaderName).Single());
            }, async () =>
            {
                client.Dispose();
                await app.DisposeAsync();
            });
        }

        var (provider, providerSink) = PipelineTests.CreateProvider();
        _ = provider.GetRequiredService<ILoggerFactory>();
        return new Instance(providerSink, async correlation =>
        {
            using var scope = provider.CreateScope();
            scope.ServiceProvider.GetRequiredService<CorrelationContext>().Initialize(correlation);
            Assert.Equal(42, await scope.ServiceProvider.GetRequiredService<ISender>().Send(new SampleQuery()));
        }, () =>
        {
            provider.Dispose();
            return ValueTask.CompletedTask;
        });
    }

    public async ValueTask DisposeAsync()
    {
        if (disposed)
            return;
        disposed = true;
        await dispose();
    }
}
