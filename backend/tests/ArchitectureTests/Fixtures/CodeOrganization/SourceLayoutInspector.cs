using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace HawalekNow.ArchitectureTests.Fixtures.CodeOrganization;

internal static class SourceLayoutInspector
{
    private static readonly HashSet<string> RequestBases =
    [
        "IRequest", "IRequestHandler", "IStreamRequest", "IStreamRequestHandler",
        "INotificationHandler", "IOutboxHandler", "AuthorizationHandler", "IAuthorizationHandler", "IExceptionHandler",
        "AbstractValidator", "IValidator", "IPasswordValidator", "IUserValidator", "IValidateOptions"
    ];

    internal static IReadOnlyList<string> Inspect(IEnumerable<(string Path, string Text)> sources)
    {
        var files = sources.Select(source => (Path: source.Path.Replace('\\', '/'),
            Syntax: CSharpSyntaxTree.ParseText(source.Text).GetCompilationUnitRoot())).ToArray();
        var bodyTypes = HttpBodyTypes(files.Select(file => file.Syntax));
        var violations = new List<string>();
        foreach (var (path, syntax) in files)
        {
            if (path.Split('/').Any(part => part is "bin" or "obj" or "Migrations")) continue;
            var declarations = syntax.DescendantNodes().OfType<BaseTypeDeclarationSyntax>().ToArray();
            foreach (var type in declarations)
            {
                var name = type.Identifier.ValueText;
                var request = type is TypeDeclarationSyntax declaration &&
                    (IsRequestHandlerOrValidator(declaration) || bodyTypes.Contains(name));
                var support = path.StartsWith("backend/tests/", StringComparison.Ordinal) && !IsTest(type);
                if (request || support)
                {
                    if (System.IO.Path.GetFileNameWithoutExtension(path) != name)
                        violations.Add($"{path}: {name} must be in {name}.cs.");
                    if (declarations.Length != 1)
                        violations.Add($"{path}: {name} must be the only type in its file.");
                    if (type.Ancestors().OfType<TypeDeclarationSyntax>().Any())
                        violations.Add($"{path}: {name} must be a top-level type.");
                }
                if (support && !path.Contains("/Fixtures/", StringComparison.Ordinal))
                    violations.Add($"{path}: {name} test support belongs in Fixtures/<Feature>/.");
                if (path.StartsWith("backend/src/", StringComparison.Ordinal))
                {
                    var expected = string.Join('.', path.Split('/').Skip(2).SkipLast(1));
                    var actual = string.Join('.', type.Ancestors().OfType<BaseNamespaceDeclarationSyntax>().Reverse().Select(ns => ns.Name.ToString()));
                    if (path != "backend/src/HawalekNow.Api/Program.cs" && actual != expected)
                        violations.Add($"{path}: {name} namespace must be {expected}.");
                    if (path.StartsWith("backend/src/HawalekNow.Application/", StringComparison.Ordinal) &&
                        type is TypeDeclarationSyntax useCase && IsUseCase(useCase) && !IsFeatureFolder(path))
                        violations.Add($"{path}: {name} belongs in Modules/<Module>/Features/<Feature>/<UseCase>/.");
                }
            }
            if (path.EndsWith("Requests.cs", StringComparison.Ordinal) && declarations.Any(type => type is TypeDeclarationSyntax declaration && IsRequestHandlerOrValidator(declaration)))
                violations.Add($"{path}: aggregate Requests.cs files are not allowed.");
        }
        return violations;
    }

    private static bool IsRequestHandlerOrValidator(TypeDeclarationSyntax type) => type is not InterfaceDeclarationSyntax &&
        (new[] { "Request", "Command", "Query", "Handler", "Validator" }.Any(suffix => type.Identifier.ValueText.EndsWith(suffix, StringComparison.Ordinal)) ||
            type.BaseList?.Types.Any(item => RequestBases.Contains(Name(item.Type))) == true);

    private static bool IsUseCase(TypeDeclarationSyntax type) => type.BaseList?.Types.Any(item =>
        Name(item.Type) is "IRequest" or "IRequestHandler" or "IStreamRequest" or "IStreamRequestHandler" or "AbstractValidator" or "IValidator") == true;

    private static bool IsFeatureFolder(string path)
    {
        var parts = path.Split('/');
        return parts.Length >= 9 && parts[3] == "Modules" && parts[5] == "Features";
    }

    private static bool IsTest(BaseTypeDeclarationSyntax type) => type is TypeDeclarationSyntax declaration &&
        declaration.Members.OfType<MethodDeclarationSyntax>().Any(method => method.AttributeLists.SelectMany(list => list.Attributes)
            .Any(attribute => AttributeName(attribute.Name) is "Fact" or "Theory"));

    private static HashSet<string> HttpBodyTypes(IEnumerable<CompilationUnitSyntax> files)
    {
        var roots = files.ToArray();
        var names = new HashSet<string>(StringComparer.Ordinal);
        foreach (var controller in roots.SelectMany(root => root.DescendantNodes().OfType<ClassDeclarationSyntax>()))
        {
            if (controller.BaseList?.Types.Any(item => Name(item.Type) is "ControllerBase" or "Controller") != true) continue;
            foreach (var action in controller.Members.OfType<MethodDeclarationSyntax>())
            {
                if (!action.AttributeLists.SelectMany(list => list.Attributes).Any(attribute => AttributeName(attribute.Name).StartsWith("Http", StringComparison.Ordinal) || AttributeName(attribute.Name) == "AcceptVerbs")) continue;
                foreach (var parameter in action.ParameterList.Parameters)
                {
                    if (parameter.AttributeLists.SelectMany(list => list.Attributes).Any(attribute => AttributeName(attribute.Name) == "FromServices")) continue;
                    AddNames(parameter.Type, names);
                }
            }
        }
        // Include nested input models, for example the weekly schedule inside BranchWrite.
        var models = roots.SelectMany(root => root.DescendantNodes().OfType<TypeDeclarationSyntax>()).Where(type => type is not InterfaceDeclarationSyntax).ToArray();
        var previous = -1;
        while (previous != names.Count)
        {
            previous = names.Count;
            foreach (var model in models.Where(type => names.Contains(type.Identifier.ValueText)))
            {
                foreach (var property in model.Members.OfType<PropertyDeclarationSyntax>()) AddNames(property.Type, names);
                var parameters = model switch
                {
                    RecordDeclarationSyntax record => record.ParameterList,
                    ClassDeclarationSyntax declaration => declaration.ParameterList,
                    _ => null
                };
                if (parameters is not null)
                    foreach (var parameter in parameters.Parameters) AddNames(parameter.Type, names);
            }
        }
        return names;
    }

    private static void AddNames(TypeSyntax? syntax, HashSet<string> names)
    {
        if (syntax is null) return;
        foreach (var name in syntax.DescendantNodesAndSelf().OfType<SimpleNameSyntax>()) names.Add(name.Identifier.ValueText);
    }

    private static string Name(TypeSyntax syntax) => syntax switch
    {
        SimpleNameSyntax simple => simple.Identifier.ValueText,
        QualifiedNameSyntax qualified => qualified.Right.Identifier.ValueText,
        AliasQualifiedNameSyntax alias => alias.Name.Identifier.ValueText,
        _ => ""
    };

    private static string AttributeName(NameSyntax syntax)
    {
        var name = Name(syntax);
        return name.EndsWith("Attribute", StringComparison.Ordinal) ? name[..^9] : name;
    }
}
