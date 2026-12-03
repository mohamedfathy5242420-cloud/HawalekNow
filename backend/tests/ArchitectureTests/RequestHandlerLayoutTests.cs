using HawalekNow.ArchitectureTests.Fixtures.CodeOrganization;

namespace HawalekNow.ArchitectureTests;

public sealed class RequestHandlerLayoutTests
{
    [Fact]
    public void Requests_handlers_and_validators_across_all_layers_and_tests_have_their_own_named_files()
    {
        var root = ModuleBoundaryInspector.Root;
        var sources = new[] { "src", "tests" }.SelectMany(folder =>
            Directory.EnumerateFiles(Path.Combine(root, "backend", folder), "*.cs", SearchOption.AllDirectories))
            .Where(path => !Path.GetRelativePath(root, path).Replace('\\', '/').Split('/').Any(part => part is "bin" or "obj" or "Migrations"))
            .Select(path => (Path.GetRelativePath(root, path), File.ReadAllText(path)));
        var violations = SourceLayoutInspector.Inspect(sources);
        Assert.True(violations.Count == 0, string.Join(Environment.NewLine, violations));
    }

    [Theory]
    [InlineData("backend/tests/IntegrationTests/CombinedTests.cs", "namespace Tests; public class CombinedTests { [Fact] public void Check() {} private sealed record SampleCommand : IRequest<int>; }", "top-level")]
    [InlineData("backend/src/HawalekNow.Infrastructure/Modules/Identity/Combined.cs", "namespace HawalekNow.Infrastructure.Modules.Identity; public class SecretCheck : IPasswordValidator<User> {}", "SecretCheck.cs")]
    [InlineData("backend/src/HawalekNow.Api/Modules/Catalog/Controller.cs", "namespace HawalekNow.Api.Modules.Catalog; public record UploadBody(string Value); public class UploadController : ControllerBase { [HttpPost] public void Upload([FromForm] UploadBody value) {} }", "UploadBody.cs")]
    [InlineData("backend/src/HawalekNow.Application/Modules/Catalog/SampleQuery.cs", "namespace HawalekNow.Application.Modules.Catalog; public record SampleQuery : IRequest<int>;", "Features/<Feature>/<UseCase>")]
    [InlineData("backend/src/HawalekNow.Application/Modules/Catalog/Features/Products/Sample/SampleQuery.cs", "namespace Wrong; public record SampleQuery : IRequest<int>;", "namespace must be")]
    [InlineData("backend/tests/IntegrationTests/Helper.cs", "namespace Tests; public class Helper {}", "Fixtures/<Feature>")]
    public void Layout_guard_rejects_combined_nested_http_validator_and_misplaced_sources(string path, string source, string expected)
    {
        Assert.Contains(SourceLayoutInspector.Inspect([(path, source)]), violation => violation.Contains(expected, StringComparison.Ordinal));
    }

    [Fact]
    public void Layout_guard_accepts_separate_use_cases_http_models_and_test_fixtures()
    {
        Assert.Empty(SourceLayoutInspector.Inspect(
        [
            ("backend/src/HawalekNow.Application/Modules/Catalog/Features/Products/Sample/SampleQuery.cs", "namespace HawalekNow.Application.Modules.Catalog.Features.Products.Sample; public record SampleQuery : IRequest<int>;"),
            ("backend/src/HawalekNow.Application/Modules/Catalog/Features/Products/Sample/SampleHandler.cs", "namespace HawalekNow.Application.Modules.Catalog.Features.Products.Sample; public class SampleHandler : IRequestHandler<SampleQuery,int> {}"),
            ("backend/src/HawalekNow.Api/Modules/Catalog/UploadBody.cs", "namespace HawalekNow.Api.Modules.Catalog; public record UploadBody(string Value);"),
            ("backend/src/HawalekNow.Api/Modules/Catalog/UploadController.cs", "namespace HawalekNow.Api.Modules.Catalog; public class UploadController : ControllerBase { [HttpPost] public void Upload(UploadBody value) {} }"),
            ("backend/tests/IntegrationTests/Fixtures/Example/SecretCheck.cs", "namespace Tests; public class SecretCheck : IPasswordValidator<User> {}")
        ]));
    }
}
