using HawalekNow.Application.Shared.Messaging;
using HawalekNow.Application.Shared.Operations;
using HawalekNow.Infrastructure.Shared.Messaging;
using HawalekNow.Infrastructure.Shared.Persistence;
using HawalekNow.UnitTests.Fixtures.Outbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HawalekNow.UnitTests;

public sealed class OutboxRegistrationTests
{
    [Fact]
    public void Metadata_and_recovery_ports_do_not_construct_handlers_or_connect_to_their_dependencies()
    {
        var services = new ServiceCollection();
        services.AddSingleton(TimeProvider.System);
        services.AddScoped(_ => new HawalekDbContext(new DbContextOptions<HawalekDbContext>()));
        services.AddOutboxPersistence().AddOutboxHandler<UnexpectedConstructionHandler>("test.unexpected-construction.v1");
        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<IOutboxRecovery>());
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<IOutboxOperations>());
        var metadata = Assert.Single(scope.ServiceProvider.GetServices<OutboxHandlerRegistration>());
        Assert.Equal("test.unexpected-construction.v1", metadata.Kind);
        Assert.Throws<InvalidOperationException>(() => metadata.Resolve(scope.ServiceProvider));
    }
}
