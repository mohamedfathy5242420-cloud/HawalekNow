using HawalekNow.Application.Modules.Locations;
using HawalekNow.Infrastructure.Modules.Identity;
using HawalekNow.IntegrationTests.Fixtures.Bootstrap;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using HawalekNow.Api.Shared.Diagnostics;

namespace HawalekNow.IntegrationTests;

public sealed class BootstrapCompositionTests
{
    [Fact]
    public void Bootstrap_failure_codes_omit_messages_data_and_line_injection()
    {
        const string secret = "p09-test-only-password-cookie-connection\r\nINJECTED";
        var error = new InvalidOperationException(secret, new IOException(secret));
        error.Data["credential"] = secret;
        var codes = BootstrapFailureDiagnostics.Describe(error);

        Assert.StartsWith("InvalidOperation[HRESULT=0x", codes);
        Assert.Contains(" -> FileSystem[HRESULT=0x", codes);
        Assert.DoesNotContain(secret, codes);
        Assert.DoesNotContain("credential", codes);
        Assert.DoesNotContain("\r", codes);
        Assert.DoesNotContain("\n", codes);
        Assert.True(codes.Length < 1024);
    }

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
