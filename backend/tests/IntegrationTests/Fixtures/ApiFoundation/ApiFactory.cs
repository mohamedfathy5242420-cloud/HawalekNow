using System.Net;
using System.Reflection;
using System.Text.Json;
using HawalekNow.Api.Shared.Diagnostics;
using HawalekNow.Api.Shared.Routing;
using HawalekNow.Api.Shared.Security;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Configuration;
using Serilog;

namespace HawalekNow.IntegrationTests.Fixtures.ApiFoundation;

internal sealed class ApiFactory(string environment, Action<IServiceCollection>? configure = null) : WebApplicationFactory<Program>
{
    private readonly string identifierKey = TestIdentityConfiguration.NewKey();
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment(environment);
        builder.ConfigureAppConfiguration((_, configuration) => configuration.AddInMemoryCollection(TestIdentityConfiguration.Values("Server=unused.invalid;Database=HawalekNow_HostContract;Integrated Security=True;Encrypt=True", identifierKey)));
        // No copied service/pipeline configuration: all normal registrations and mappings come from Program.
        builder.ConfigureTestServices(services =>
        {
            services.AddDataProtection().UseEphemeralDataProtectionProvider();
            configure?.Invoke(services);
        });
    }
}
