using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Spike.Arch;

// The facts of each type declared in the source of the given compiles. The compiles can come from any input:
// a folder scan, a build log or the MSBuild workspace. Each path is relative to the root folder.
// A project with more than one target framework gives more than one compile: the first one wins.
public static class CompilationFacts {
    public static FactsResult Read(IEnumerable<Compilation> compilations, string root) {
        var errors = new List<string>();
        var declarations = new Dictionary<string, (List<string> Paths, int Line, Traits Traits, List<Use> Uses)>();
        foreach (var compilation in compilations.DistinctBy(c => c.AssemblyName)) {
            errors.AddRange(compilation.GetDiagnostics()
                .Where(d => d.Severity == DiagnosticSeverity.Error)
                .Select(d => $"{compilation.AssemblyName}: {Relative(root, d.Location.SourceTree?.FilePath ?? "")}:{d.Location.GetLineSpan().StartLinePosition.Line + 1}: {d.Id} {d.GetMessage()}"));

            foreach (var tree in compilation.SyntaxTrees) {
                var model = compilation.GetSemanticModel(tree);
                var path = Relative(root, tree.FilePath);
                foreach (var node in tree.GetRoot().DescendantNodes().OfType<BaseTypeDeclarationSyntax>()) {
                    if (model.GetDeclaredSymbol(node) is not INamedTypeSymbol symbol) continue;
                    var name = Name(symbol);
                    if (!declarations.TryGetValue(name, out var entry)) {
                        entry = ([], node.Identifier.GetLocation().GetLineSpan().StartLinePosition.Line + 1, Traits(symbol), []);
                        declarations[name] = entry;
                    }
                    entry.Paths.Add(path);
                    entry.Uses.AddRange(Uses(node, model, symbol, path));
                }
            }
        }

        var types = declarations
            .Select(d => new TypeFacts(d.Key, d.Value.Paths, d.Value.Line, d.Value.Traits, d.Value.Uses))
            .ToList();
        return new FactsResult(types, errors);
    }

    // Each name in the type, except in its nested type declarations: they are types of their own.
    // A lambda, a local function or an async method is syntax inside its owner, so it needs no special case.
    static IEnumerable<Use> Uses(BaseTypeDeclarationSyntax declaration, SemanticModel model, INamedTypeSymbol self, string path) {
        var nodes = declaration.DescendantNodes(n => n == declaration || n is not BaseTypeDeclarationSyntax);
        foreach (var node in nodes) {
            var symbol = node switch {
                SimpleNameSyntax name => model.GetSymbolInfo(name).Symbol ?? model.GetSymbolInfo(name).CandidateSymbols.FirstOrDefault(),
                ImplicitObjectCreationExpressionSyntax creation => model.GetTypeInfo(creation).Type,
                _ => null,
            };
            foreach (var type in TypesOf(symbol))
                if (!SymbolEqualityComparer.Default.Equals(type, self))
                    yield return new Use(Name(type), path, node.GetLocation().GetLineSpan().StartLinePosition.Line + 1);
        }
    }

    // A member gives its type; a type gives itself and its type arguments.
    static IEnumerable<INamedTypeSymbol> TypesOf(ISymbol? symbol) => symbol switch {
        ITypeSymbol type => Named(type),
        IMethodSymbol method => Named(method.ReducedFrom?.ContainingType ?? method.ContainingType),
        IFieldSymbol or IPropertySymbol or IEventSymbol => Named(symbol.ContainingType),
        _ => [],
    };

    static IEnumerable<INamedTypeSymbol> Named(ITypeSymbol? type) {
        switch (type) {
            case IArrayTypeSymbol array:
                foreach (var t in Named(array.ElementType)) yield return t;
                break;
            case INamedTypeSymbol { TypeKind: TypeKind.Error }:
                break;   // an unknown type: the compile errors report it
            case INamedTypeSymbol named:
                yield return named.OriginalDefinition;
                foreach (var argument in named.TypeArguments)
                foreach (var t in Named(argument))
                    yield return t;
                break;
        }
    }

    static string Name(INamedTypeSymbol symbol) {
        var name = symbol.MetadataName;
        for (var outer = symbol.ContainingType; outer is not null; outer = outer.ContainingType)
            name = outer.MetadataName + "+" + name;
        return symbol.ContainingNamespace is null or { IsGlobalNamespace: true } ? name : symbol.ContainingNamespace.ToDisplayString() + "." + name;
    }

    static Traits Traits(INamedTypeSymbol symbol) => new(
        IsSealed: symbol.TypeKind == TypeKind.Class && symbol.IsSealed && !symbol.IsStatic,
        IsAbstract: symbol.TypeKind == TypeKind.Class && symbol.IsAbstract && !symbol.IsStatic,
        IsStatic: symbol.IsStatic,
        IsRecord: symbol.IsRecord,
        IsInterface: symbol.TypeKind == TypeKind.Interface,
        IsStruct: symbol.TypeKind == TypeKind.Struct);

    static string Relative(string root, string path) =>
        Path.IsPathRooted(path) ? Path.GetRelativePath(root, path).Replace('\\', '/') : path.Replace('\\', '/');
}
