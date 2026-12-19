using HawalekNow.Infrastructure.Modules.Favorites;
using HawalekNow.Infrastructure.Modules.Analytics;
using HawalekNow.Api.Modules.Analytics;
using HawalekNow.Infrastructure.Modules.Reports;
using HawalekNow.Infrastructure.Modules.Notifications;
using HawalekNow.Infrastructure.Modules.Search;
using HawalekNow.Api.Shared.Diagnostics;
using HawalekNow.Api.Modules.Identity;
using HawalekNow.Api.Modules.Catalog;
using HawalekNow.Api.Shared.Security;
using HawalekNow.Api.Shared.Errors;
using HawalekNow.Api.Shared.OpenApi;
using HawalekNow.Api.Shared.Routing;
using HawalekNow.Application.Shared;
using HawalekNow.Application.Modules.Locations;
using HawalekNow.Infrastructure.Modules.Identity;
using HawalekNow.Infrastructure.Modules.Merchants;
using HawalekNow.Infrastructure.Modules.Catalog;
using HawalekNow.Infrastructure.Modules.Locations;
using HawalekNow.Infrastructure.Shared.Persistence;
using HawalekNow.Infrastructure.Shared.Messaging;
using Scalar.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Serilog;

if (args.Contains("--seed-reference-data", StringComparer.Ordinal))
{
    var bootstrapStage = "configuration";
    try
    {
        if (args.Contains("--seed-admin", StringComparer.Ordinal))
            throw new InvalidOperationException("Choose one explicit bootstrap command.");
        var bootstrap = Host.CreateApplicationBuilder(args.Where(argument => argument != "--seed-reference-data").ToArray());
        bootstrap.Logging.ClearProviders();
        Program.AddReferenceSeedBootstrap(bootstrap.Services, bootstrap.Configuration);
        bootstrapStage = "services";
        using var bootstrapHost = bootstrap.Build();
        await using var scope = bootstrapHost.Services.CreateAsyncScope();
        bootstrapStage = "source";
        scope.ServiceProvider.GetRequiredService<IReferenceSeedSource>().Read();
        bootstrapStage = "seed";
        var result = await scope.ServiceProvider.GetRequiredService<IReferenceDataSeeder>().SeedAsync();
        Console.WriteLine($"Reference seed completed. Added activities={result.ActivitiesAdded}; governorates={result.GovernoratesAdded}; cities={result.CitiesAdded}; areas={result.AreasAdded}. Existing Admin data preserved; nationwide completeness not claimed.");
    }
    catch (Exception error)
    {
        Console.Error.WriteLine("Reference seed failed. Check the reviewed database configuration and pinned dataset.");
        Console.Error.WriteLine("Reference seed diagnostic (" + bootstrapStage + "): " + BootstrapFailureDiagnostics.Describe(error));
        Environment.ExitCode = 1;
    }

    return;
}

if (args.Contains("--seed-admin", StringComparer.Ordinal))
{
    var bootstrapStage = "configuration";
    try
    {
        var bootstrap = Host.CreateApplicationBuilder(args.Where(argument => argument != "--seed-admin").ToArray());
        bootstrap.Logging.ClearProviders();
        Program.AddAdminSeedBootstrap(bootstrap.Services, bootstrap.Configuration);
        bootstrapStage = "services";
        using var bootstrapHost = bootstrap.Build();
        await using var scope = bootstrapHost.Services.CreateAsyncScope();
        bootstrapStage = "seed";
        await scope.ServiceProvider.GetRequiredService<AdminSeeder>().SeedAsync(AdminSeedSettings.Read(bootstrap.Configuration));
        Console.WriteLine("Admin bootstrap completed. Existing accounts were preserved.");
    }
    catch (Exception error)
    {
        // Operator-only codes omit settings, exception messages, stack traces and data.
        Console.Error.WriteLine("Admin bootstrap failed. Check local configuration and database availability.");
        Console.Error.WriteLine("Admin seed diagnostic (" + bootstrapStage + "): " + BootstrapFailureDiagnostics.Describe(error));
        Environment.ExitCode = 1;
    }

    return;
}

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddSerilog(configuration => configuration.ConfigureSafePipelineLogging()
    .WriteTo.Console(new Serilog.Formatting.Json.JsonFormatter(renderMessage: true)), preserveStaticLogger: true);
builder.Services.AddApplication();
builder.Services.AddIdentityAuthentication();
builder.Services.AddAccountPolicies();
builder.Services.AddBrowserSecurity().AddIdentityRateLimits();
builder.Services.AddReferenceDataRateLimits();
builder.Services.AddSearchRateLimits();
builder.Services.AddMerchantRateLimits();
builder.Services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme).Configure<SessionTokens, TimeProvider>((options, tokens, clock) => options.TokenValidationParameters = tokens.Validation(clock));
builder.Services.AddPersistence(builder.Configuration).AddIdentityPersistence().AddMerchantAccounts().AddMerchantStores().AddBackgroundProcessing();
builder.Services.AddCatalogReferenceData();
builder.Services.AddFavorites();
builder.Services.AddAnalytics();
builder.Services.AddScoped<VisitorIdentity>();
builder.Services.AddReports();
builder.Services.AddReportNotifications();
builder.Services.AddLocationsReferenceData();
builder.Services.AddSearchReferenceData();
builder.Services.AddApiErrorHandling().AddMvcOptions(options => options.Conventions.Add(new ApiV1RouteConvention()));
builder.Services.AddHealthChecks();
builder.Services.AddOpenApi("v1", options => options
    .AddDocumentTransformer<ApiDocumentTransformer>()
    .AddOperationTransformer<ApiSecurityOperationTransformer>());
var app = builder.Build();
app.UseApiErrorHandling();
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.Use(async (context, next) =>
{
    if (context.User.Identity?.IsAuthenticated == true && context.Request.Cookies.ContainsKey(BrowserSecurity.AnalyticsCookie))
        context.Response.Cookies.Delete(BrowserSecurity.AnalyticsCookie, new CookieOptions { HttpOnly = true, Secure = true, SameSite = SameSiteMode.Strict, Path = "/" });
    if (context.User.IsInRole("Admin") && Guid.TryParseExact(context.User.FindFirst("sub")?.Value, "N", out var actor))
        context.RequestServices.GetRequiredService<HawalekNow.Application.Shared.Auditing.AuditContext>().InitializeAdmin(actor);
    await next(context);
});
app.Use(async (context, next) =>
{
    if (context.Request.Path.StartsWithSegments("/api/v1/identity") || context.User.Identity?.IsAuthenticated == true)
        context.Response.Headers.CacheControl = "no-store";
    await next(context);
});
if (app.Environment.IsDevelopment())
{
    // Only this document exists. Let unknown names fall through to the existing safe 404 policy.
    app.MapOpenApi("/openapi/{documentName:regex(^v1$)}.json");
    app.MapScalarApiReference(options => options.WithTitle("HawalekNow API").DisableDefaultFonts());
}

app.MapControllers();
app.Run();
// WebApplicationFactory boots this production entry point, including its registrations and environment gates.
public partial class Program
{
    public static IServiceCollection AddReferenceSeedBootstrap(IServiceCollection services, IConfiguration configuration) =>
        services.AddPersistence(configuration).AddCatalogSeedData().AddLocationsSeedData();

    public static IServiceCollection AddAdminSeedBootstrap(IServiceCollection services, IConfiguration configuration)
    {
        var connection = configuration.GetConnectionString("Application")
            ?? throw new InvalidOperationException("Configure the application database before explicit bootstrap.");
        return services.AddPersistence(connection).AddAdminSeed();
    }
}
