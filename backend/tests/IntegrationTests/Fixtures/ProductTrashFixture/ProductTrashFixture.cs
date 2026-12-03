using HawalekNow.Application.Modules.Catalog.Models;
using HawalekNow.Application.Shared.Results;
using HawalekNow.Infrastructure.Modules.Catalog;
using HawalekNow.Infrastructure.Modules.Identity;
using HawalekNow.Infrastructure.Modules.Merchants;
using HawalekNow.Infrastructure.Shared.Messaging;
using HawalekNow.Infrastructure.Shared.Persistence;
using HawalekNow.Infrastructure.Shared.Storage;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.IntegrationTests;
// Every test instance owns its database and root: a real Outbox/Hangfire worker cannot consume
// another test's intents with a different filesystem root or controlled clock.
public abstract class ProductTrashFixture : IAsyncLifetime
{
    protected SqlDatabase Database { get; } = new();
    protected ManualTimeProvider Clock { get; } = new(TimeProvider.System.GetUtcNow());
    protected string Root { get; } = StoreTestData.Root();
    protected IdentityApiFactory Factory { get; private set; } = null!;
    protected LocalFileStorage Files { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        await Database.InitializeAsync();
        Files = new(Root, Clock);
        Factory = CreateFactory();
        _ = Factory.Services;
    }

    private IdentityApiFactory CreateFactory(bool background = false, Action<IServiceCollection>? configure = null) => new(Database, Clock, configure: configure, settings: new Dictionary<string, string?> { ["FileStorage:Root"] = Root, ["Background:Enabled"] = background ? "true" : "false" });
    public async Task DisposeAsync()
    {
        await Factory.DisposeAsync();
        await Database.DisposeAsync();
    }

    protected async Task RestartAsync(bool background = false, Action<IServiceCollection>? configure = null)
    {
        await Factory.DisposeAsync();
        Factory = CreateFactory(background, configure);
        _ = Factory.Services;
    }

    protected PayloadProtection Protection => new(TestIdentityConfiguration.Create(Database.ConnectionString, Database.IdentifierKey));

    protected ProductLifecycleService Lifecycle(HawalekDbContext context) => new(context, ProductPublicationTestData.Service(context, Clock), new StoreContentAccess(context, new MerchantStoreAccess(context, new AccountAccess(context, new IdentityStateLock(context)))), new OutboxWriter(context, Clock), Protection, Clock);
    protected ProductPurgeJob PurgeJob(HawalekDbContext context) => new(context, new StoreContentMaintenance(context, new AccountAccess(context, new IdentityStateLock(context))), new StoredImageDeletionIntents(new OutboxWriter(context, Clock), Protection), Clock);
    protected async Task<(ProductPublicationSetup Seed, ProductDto Product)> SetupAsync(bool published = true, bool approved = true, int images = 1)
    {
        var setup = await ProductPublicationTestData.CreateAsync(Database, Factory, approved, images: 0);
        var actual = TimeProvider.System.GetUtcNow();
        if (actual > Clock.GetUtcNow())
            Clock.Advance(actual - Clock.GetUtcNow());
        await using var context = Database.CreateContext();
        var service = ProductPublicationTestData.Service(context, Clock);
        var product = (await service.OwnAsync(setup.Owner.Id, setup.Product.Id, default)).Value;
        for (var index = 0; index < images; index++)
        {
            var result = await ProductImageTestData.Service(Database, context, Files, Clock).UploadAsync(setup.Owner.Id, product.Id, product.RowVersion, new MemoryStream(StorageTestImages.Png(3 + index, 2)), default);
            Assert.True(result.IsSuccess);
            product = result.Value;
        }

        if (published)
        {
            var result = await service.PublishAsync(setup.Owner.Id, product.Id, product.RowVersion, default);
            Assert.True(result.IsSuccess);
            product = result.Value;
        }

        return (setup, product);
    }

    protected async Task<ProductDto> OwnAsync(Guid actorId, Guid productId)
    {
        await using var context = Database.CreateContext();
        return (await ProductPublicationTestData.Service(context, Clock).OwnAsync(actorId, productId, default)).Value;
    }

    protected async Task<ProductDto> DeleteAsync(Guid actorId, ProductDto product)
    {
        await using var context = Database.CreateContext();
        var result = await Lifecycle(context).DeleteAsync(actorId, product.Id, product.RowVersion, default);
        Assert.True(result.IsSuccess);
        return result.Value;
    }

    protected async Task<Result<ProductDto>> RestoreAsync(Guid actorId, ProductDto product)
    {
        await using var context = Database.CreateContext();
        return await Lifecycle(context).RestoreAsync(actorId, product.Id, product.RowVersion, default);
    }

    protected async Task PurgeAsync(Guid productId, Guid generation)
    {
        await using var scope = Factory.Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<ProductPurgeJob>().RunAsync(productId, generation, default);
    }

    protected async Task PumpAsync()
    {
        await using var scope = Factory.Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<OutboxPump>().RunAsync(default);
    }
}
