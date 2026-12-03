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

internal sealed class ThrowingHealthService : HealthCheckService
{
    public override Task<HealthReport> CheckHealthAsync(Func<HealthCheckRegistration, bool>? predicate, CancellationToken cancellationToken = default) => throw new InvalidOperationException(ApiFoundationTests.Secret);
}
