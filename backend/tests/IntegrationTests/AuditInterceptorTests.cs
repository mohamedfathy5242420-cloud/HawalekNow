using HawalekNow.Application.Modules.Catalog.Abstractions;
using HawalekNow.Application.Shared.Auditing;
using HawalekNow.Domain.Modules.Catalog;
using HawalekNow.Domain.Shared.Auditing;
using HawalekNow.Infrastructure.Shared.Auditing;
using HawalekNow.Infrastructure.Shared.Persistence;
using HawalekNow.Infrastructure.Shared.Messaging;
using HawalekNow.IntegrationTests.Fixtures.Auditing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.IntegrationTests;

public sealed class AuditInterceptorTests : IAsyncLifetime
{
    private readonly SqlDatabase database = new();
    public Task InitializeAsync() => database.InitializeAsync();
    public Task DisposeAsync() => database.DisposeAsync();

    [Fact]
    public async Task Automatic_reference_audit_commits_and_rolls_back_with_its_canonical_change()
    {
        var actor = Guid.NewGuid();
        var activity = Activity.Create("نشاط", "Original");
        await using (var context = AuditTestData.Context(database, actor))
        {
            context.Add(activity);
            await context.SaveChangesAsync();
        }
        await using (var context = AuditTestData.Context(database, actor))
        {
            await using var transaction = await context.BeginAsync();
            var entity = await context.Set<Activity>().SingleAsync();
            entity.Rename("نشاط جديد", "Changed");
            entity.SetActive(false);
            await context.SaveChangesAsync();
            var change = await context.Set<AuditEntry>().OrderByDescending(value => value.OccurredAt).ThenByDescending(value => value.Id).FirstAsync();
            Assert.Contains("Original", AuditService.ReadValues(change.PreviousValues)!.Values);
            Assert.Contains("Changed", AuditService.ReadValues(change.CurrentValues)!.Values);
        }
        await using var read = database.CreateContext();
        Assert.Equal("Original", (await read.Set<Activity>().SingleAsync()).NameEn);
        var audit = await read.Set<AuditEntry>().SingleAsync();
        Assert.Equal(actor, audit.ActorId);
        Assert.Equal(activity.Id, audit.TargetId);
        Assert.Empty(AuditService.ReadValues(audit.PreviousValues)!);
    }

    [Fact]
    public async Task Competing_versions_commit_only_one_update_and_one_audit()
    {
        await using (var setup = database.CreateContext())
        {
            setup.Add(Activity.Create("نشاط", "Original"));
            await setup.SaveChangesAsync();
        }
        await using var first = AuditTestData.Context(database, Guid.NewGuid());
        await using var second = AuditTestData.Context(database, Guid.NewGuid());
        var one = await first.Set<Activity>().SingleAsync();
        var two = await second.Set<Activity>().SingleAsync();
        one.Rename("فائز", "Winner");
        one.SetActive(false);
        two.Rename("قديم", "Stale");
        await first.SaveChangesAsync();
        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => second.SaveChangesAsync());
        await using var read = database.CreateContext();
        Assert.Equal("Winner", (await read.Set<Activity>().SingleAsync()).NameEn);
        Assert.Single(await read.Set<AuditEntry>().ToArrayAsync());
    }

    [Fact]
    public async Task Production_registration_enriches_explicit_audit_once_and_the_existing_reader_returns_values()
    {
        await using var factory = new IdentityApiFactory(database);
        var setup = await ProductPublicationTestData.CreateAsync(database, factory);
        await using (var scope = factory.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<AuditContext>().InitializeAdmin(setup.Admin.Id);
            var context = scope.ServiceProvider.GetRequiredService<HawalekDbContext>();
            await using var transaction = await context.BeginAsync();
            var product = await context.Set<Product>().SingleAsync(value => value.Id == setup.Product.Id);
            Assert.True(ProductText.TryCreate("Updated product", "public details", "public product note", out var text));
            product.Update(text!, product.CategoryId, DateTimeOffset.UtcNow);
            context.Add(AuditEntry.Record(setup.Admin.Id, "Product.Admin.Update", "Product", product.Id, "reviewed", DateTimeOffset.UtcNow));
            await context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        await using var read = database.CreateContext();
        var row = await read.Set<AuditEntry>().SingleAsync(value => value.TargetKind == "Product" && value.TargetId == setup.Product.Id && value.Operation == "Product.Admin.Update");
        Assert.Equal("reviewed", row.Reason);
        Assert.Contains("Updated product", AuditService.ReadValues(row.CurrentValues)!.Values);
        Assert.True(await read.Set<OutboxMessage>().AnyAsync());
        await using var reader = factory.Services.CreateAsyncScope();
        var page = await reader.ServiceProvider.GetRequiredService<IProductAdministration>().AuditAsync(setup.Admin.Id, setup.Product.Id, 1, 20, default);
        Assert.True(page.IsSuccess);
        Assert.Contains(page.Value.Items, value => value.CurrentValues?.Values.Contains("Updated product") == true);
    }
}
