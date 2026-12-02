using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace HawalekNow.ArchitectureTests;

internal sealed record ProductionSource(string Layer, string Path, string Text);
