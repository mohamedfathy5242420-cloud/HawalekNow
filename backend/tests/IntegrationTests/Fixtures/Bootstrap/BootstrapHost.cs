using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace HawalekNow.IntegrationTests.Fixtures.Bootstrap;

public static class BootstrapHost
{
    public static HostApplicationBuilder Create()
    {
        var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
        {
            EnvironmentName = Environments.Development
        });
        builder.Logging.ClearProviders();
        // Host validation and dependency resolution only; this fixture never opens SQL.
        builder.Configuration.AddInMemoryCollection(TestIdentityConfiguration.Values(
            "Server=127.0.0.1,1;Database=HN_P09_Unopened_Bootstrap;Integrated Security=True;Encrypt=True;Connect Timeout=1",
            TestIdentityConfiguration.NewKey()));
        return builder;
    }
}
