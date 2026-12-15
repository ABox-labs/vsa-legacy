using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Spike.Arch;

// Facts from the source: one CSharpCompilation of the .cs files under the root folder, with no MSBuild.
// The references are the assemblies of the running process. Each path is relative to the root folder.
public sealed class SourceFacts(string root, IReadOnlyList<string> globalUsings) : IFactSource {
    static readonly string[] IgnoredFolders = ["bin", "obj"];

    public FactsResult Read() {
        var compilation = Compile();
        var errors = compilation.GetDiagnostics()
            .Where(d => d.Severity == DiagnosticSeverity.Error)
            .Select(d => $"{Relative(d.Location.SourceTree?.FilePath ?? "")}:{d.Location.GetLineSpan().StartLinePosition.Line + 1}: {d.Id} {d.GetMessage()}")
            .ToList();

        var declarations = new Dictionary<INamedTypeSymbol, (List<string> Paths, int Line, List<Use> Uses)>(SymbolEqualityComparer.Default);
        foreach (var tree in compilation.SyntaxTrees.Where(t => t.FilePath.Length > 0)) {
            var model = compilation.GetSemanticModel(tree);
            var path = Relative(tree.FilePath);
            foreach (var node in tree.GetRoot().DescendantNodes().OfType<BaseTypeDeclarationSyntax>()) {
                if (model.GetDeclaredSymbol(node) is not { } symbol) continue;
                if (!declarations.TryGetValue(symbol, out var entry)) {
                    entry = ([], node.Identifier.GetLocation().GetLineSpan().StartLinePosition.Line + 1, []);
                    declarations[symbol] = entry;
                }
                entry.Paths.Add(path);
                entry.Uses.AddRange(Uses(node, model, symbol, path));
            }
        }

        var types = declarations
            .Select(d => new TypeFacts(Name(d.Key), d.Value.Paths, d.Value.Line, Traits(d.Key), d.Value.Uses))
            .ToList();
        return new FactsResult(types, errors);
    }

    CSharpCompilation Compile() {
        var parse = new CSharpParseOptions(LanguageVersion.Latest);
        var files = Directory.EnumerateFiles(root, "*.cs", SearchOption.AllDirectories)
            .Where(f => !Relative(f).Split('/').Any(part => IgnoredFolders.Contains(part)));
        var trees = files.Select(f => CSharpSyntaxTree.ParseText(File.ReadAllText(f), parse, f)).ToList();
        if (globalUsings.Count > 0)
            trees.Add(CSharpSyntaxTree.ParseText(string.Concat(globalUsings.Select(u => $"global using {u};\n")), parse));

        var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
            .Split(Path.PathSeparator)
            .Select(dll => MetadataReference.CreateFromFile(dll));

        return CSharpCompilation.Create("Check", trees, references,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable));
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

    string Relative(string path) => Path.GetRelativePath(root, path).Replace('\\', '/');
}
