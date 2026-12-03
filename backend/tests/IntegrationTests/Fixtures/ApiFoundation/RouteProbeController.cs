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

namespace HawalekNow.IntegrationTests;

[ApiController]
[Route("_tests/routes")]
[ApiExplorerSettings(IgnoreApi = true)]
public sealed class RouteProbeController : ControllerBase
{
    [HttpGet]
    public ContentResult Get() => Content("test-only", "text/plain");
}
