using HawalekNow.Application.Modules.Locations;
using HawalekNow.Infrastructure.Modules.Identity;
using HawalekNow.IntegrationTests.Fixtures.Bootstrap;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace HawalekNow.IntegrationTests;

public sealed class BootstrapCompositionTests
{
    [Fact]
    public void Reference_seed_bootstrap_validates_in_Development_without_web_worker_dependencies()
    {
        var builder = BootstrapHost.Create();
        Program.AddReferenceSeedBootstrap(builder.Services, builder.Configuration);
        using var host = builder.Build();
        using var scope = host.Services.CreateScope();
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<IReferenceDataSeeder>());
        Assert.Empty(host.Services.GetServices<IHostedService>());
    }

    [Fact]
    public void Admin_seed_bootstrap_validates_in_Development_without_web_worker_dependencies()
    {
        var builder = BootstrapHost.Create();
        Program.AddAdminSeedBootstrap(builder.Services, builder.Configuration);
        using var host = builder.Build();
        using var scope = host.Services.CreateScope();
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<AdminSeeder>());
        Assert.Empty(host.Services.GetServices<IHostedService>());
    }
}
