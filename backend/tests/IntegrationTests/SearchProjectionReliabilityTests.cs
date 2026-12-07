using HawalekNow.Application.Modules.Search.Abstractions;
using HawalekNow.Application.Modules.Search.Contracts;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Modules.Search;
using HawalekNow.Infrastructure.Shared.Messaging;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.IntegrationTests;

public sealed class SearchProjectionReliabilityTests(SqlDatabase database) : IClassFixture<SqlDatabase>
{
    [Fact]
    public async Task Projection_write_failure_rolls_back_then_outbox_retry_refreshes_actual_full_text_without_losing_source_commit()
    {
        var clock = new ManualTimeProvider(DateTimeOffset.UtcNow);
        var failure = new FailSearchProjectionSave();
        await using var factory = new IdentityApiFactory(database, clock, configure: services =>
            services.AddDbContext<HawalekDbContext>(options => options.AddInterceptors(failure)));
        var seed = await SearchTestData.PreciseAsync(database, factory);
        using (var write = factory.Services.CreateScope())
        {
            var context = write.ServiceProvider.GetRequiredService<HawalekDbContext>();
            await using var transaction = await context.BeginAsync();
            var product = await context.Set<Product>().SingleAsync(value => value.Id == seed.Product.Id);
            Assert.True(ProductText.TryCreate("linen", product.Details, product.Notes, out var text));
            product.Update(text!, product.CategoryId, clock.GetUtcNow());
            await context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        failure.Armed = true;
        using (var pump = factory.Services.CreateScope())
            await pump.ServiceProvider.GetRequiredService<OutboxPump>().RunAsync(CancellationToken.None);
        await using (var verify = database.CreateContext())
        {
            var intent = await verify.Set<OutboxMessage>().SingleAsync(value => value.Kind == SearchRefreshMessage.Kind);
            Assert.Equal(OutboxState.Pending, intent.State);
            Assert.Equal(1, intent.Attempts);
            Assert.Equal("delivery.failed", intent.LastFailureCode);
            Assert.Equal("linen", (await verify.Set<Product>().SingleAsync(value => value.Id == seed.Product.Id)).Name);
            Assert.Equal(SearchText.Normalize(seed.Product.Name), (await verify.Set<SearchDocument>().SingleAsync(value => value.Kind == "Product" && value.SourceId == seed.Product.Id)).NameText);
        }
        clock.Advance(TimeSpan.FromMinutes(10));
        using (var pump = factory.Services.CreateScope())
            await pump.ServiceProvider.GetRequiredService<OutboxPump>().RunAsync(CancellationToken.None);
        using var read = factory.Services.CreateScope();
        var contextAfterRetry = read.ServiceProvider.GetRequiredService<HawalekDbContext>();
        var sent = await contextAfterRetry.Set<OutboxMessage>().SingleAsync(value => value.Kind == SearchRefreshMessage.Kind);
        Assert.Equal(OutboxState.Sent, sent.State);
        Assert.Equal(2, sent.Attempts);
        Assert.Equal("", sent.ProtectedPayload);
        await FullTextProbe.WaitAsync(contextAfterRetry, "\"linen\"", 1);
        await FullTextProbe.WaitAsync(contextAfterRetry, "\"منتج\"", 0);
        var result = await read.ServiceProvider.GetRequiredService<ISearchService>().SearchAsync(new("linen", 0, 0), CancellationToken.None);
        Assert.True(result.IsSuccess);
        Assert.Equal(2, result.Value.Items.Length);
        Assert.All(result.Value.Items, value => Assert.Equal("linen", value.Name));
    }
}
