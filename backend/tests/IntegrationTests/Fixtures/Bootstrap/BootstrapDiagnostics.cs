using System.Reflection;
using System.Data.Common;
using System.Runtime.Loader;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace HawalekNow.IntegrationTests.Fixtures.Bootstrap;

// Compiled separately only by the isolated drill after a real CLI failure.
// Never emit exception messages, stack traces, configuration or user data.
public static class BootstrapDiagnostics
{
    public static async Task<int> RunAsync(string[] args)
    {
        var stage = "load published application";
        try
        {
            if (args.Length is < 1 or > 2 || args[0] is not ("references" or "admin" or "composition"))
                throw new ArgumentException("Choose an explicit diagnostic mode.");
            var directory = args.Length > 1 ? Path.GetFullPath(args[1]) : "/app";
            AssemblyLoadContext.Default.Resolving += (_, name) =>
            {
                var path = Path.Combine(directory, name.Name + ".dll");
                return File.Exists(path) ? AssemblyLoadContext.Default.LoadFromAssemblyPath(path) : null;
            };
            var api = Assembly.LoadFrom(Path.Combine(directory, "HawalekNow.Api.dll"));
            var application = Assembly.Load("HawalekNow.Application");
            var infrastructure = Assembly.Load("HawalekNow.Infrastructure");
            var references = args[0] != "admin";
            var builder = Host.CreateApplicationBuilder(Array.Empty<string>());
            builder.Logging.ClearProviders();
            stage = "validate owned test target";
            if (args[0] != "composition")
            {
                var connection = new DbConnectionStringBuilder
                {
                    ConnectionString = builder.Configuration.GetConnectionString("Application") ?? ""
                };
                if (!connection.TryGetValue("Database", out var database) ||
                    !Regex.IsMatch(database.ToString() ?? "", "^HN_P09_Clean_[a-f0-9]{32}$", RegexOptions.CultureInvariant) ||
                    !connection.TryGetValue("Server", out var server) || server.ToString() != "sql,1433" ||
                    !Regex.IsMatch(builder.Configuration["P09_CLEAN_ROOM_OWNER"] ?? "", "^p09-clean-[a-f0-9]{32}$", RegexOptions.CultureInvariant))
                    throw new InvalidOperationException("Only the isolated generated clean-room target is permitted.");
            }
            stage = "compose bootstrap services";
            api.GetType("Program", true)!.GetMethod(references ? "AddReferenceSeedBootstrap" : "AddAdminSeedBootstrap")!
                .Invoke(null, [builder.Services, builder.Configuration]);
            using var host = builder.Build();
            await using var scope = host.Services.CreateAsyncScope();
            Task operation;
            if (references)
            {
                stage = "read embedded reference dataset";
                var source = application.GetType("HawalekNow.Application.Modules.Locations.IReferenceSeedSource", true)!;
                source.GetMethod("Read")!.Invoke(scope.ServiceProvider.GetRequiredService(source), null);
                if (args[0] == "composition")
                {
                    Console.WriteLine(JsonSerializer.Serialize(new { status = "Passed", stage, kind = "Composition and embedded dataset only" }));
                    return 0;
                }
                stage = "execute reference seeder";
                var seeder = application.GetType("HawalekNow.Application.Modules.Locations.IReferenceDataSeeder", true)!;
                operation = (Task)seeder.GetMethod("SeedAsync")!.Invoke(scope.ServiceProvider.GetRequiredService(seeder), [CancellationToken.None])!;
            }
            else
            {
                stage = "read Admin seed settings";
                var settings = infrastructure.GetType("HawalekNow.Infrastructure.Modules.Identity.AdminSeedSettings", true)!;
                var value = settings.GetMethod("Read")!.Invoke(null, [builder.Configuration]);
                stage = "execute Admin seeder";
                var seeder = infrastructure.GetType("HawalekNow.Infrastructure.Modules.Identity.AdminSeeder", true)!;
                operation = (Task)seeder.GetMethod("SeedAsync")!.Invoke(scope.ServiceProvider.GetRequiredService(seeder), [value, CancellationToken.None])!;
            }
            await operation;
            Console.WriteLine(JsonSerializer.Serialize(new { status = "Passed", stage, kind = "Diagnostic replay only; original CLI outcome is unchanged" }));
            return 0;
        }
        catch (Exception error)
        {
            var types = new List<object>();
            for (Exception? current = error; current is not null && types.Count < 10; current = current.InnerException)
            {
                var number = current.GetType().GetProperty("Number")?.GetValue(current) as int?;
                types.Add(new { type = current.GetType().FullName, sqlNumber = number, hResult = current.HResult });
            }
            Console.WriteLine(JsonSerializer.Serialize(new { status = "Failed", stage, errors = types }));
            return 1;
        }
    }
}
