using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Umpire.Spike.PathGenerator;

[Generator]
public sealed class TypePathGenerator : IIncrementalGenerator {
    public void Initialize(IncrementalGeneratorInitializationContext context) {
        var root = context.AnalyzerConfigOptionsProvider.Select((options, _) =>
            options.GlobalOptions.TryGetValue("build_property.projectdir", out var folder) ? folder.Replace('\\', '/') : "");
        var types = context.SyntaxProvider.CreateSyntaxProvider(
                (node, _) => node is BaseTypeDeclarationSyntax,
                (syntax, _) => syntax.SemanticModel.GetDeclaredSymbol(syntax.Node) is INamedTypeSymbol symbol && Visible(symbol)
                    ? new TypePath(Key(symbol), syntax.Node.SyntaxTree.FilePath.Replace('\\', '/'))
                    : null)
            .Where(type => type is not null)
            .Collect();
        context.RegisterSourceOutput(types.Combine(root), (output, input) => output.AddSource("TypePaths.g.cs",
            string.Concat(input.Left.Distinct().Select(type => Attribute(type!, input.Right)))));
    }

    static string Attribute(TypePath type, string root) {
        var path = type.Path.StartsWith(root) ? type.Path.Substring(root.Length) : type.Path;
        return $"[assembly: System.Reflection.AssemblyMetadata({Literal("Umpire.Path:" + type.Key)}, {Literal(path)})]\n";
    }

    static bool Visible(INamedTypeSymbol symbol) => symbol.ContainingType is null
        ? symbol.DeclaredAccessibility == Accessibility.Public
        : symbol.DeclaredAccessibility is Accessibility.Public or Accessibility.Protected or Accessibility.ProtectedOrInternal && Visible(symbol.ContainingType);

    static string Literal(string text) => SymbolDisplay.FormatLiteral(text, true);

    static string Key(INamedTypeSymbol symbol) {
        var name = symbol.MetadataName;
        for (var outer = symbol.ContainingType; outer is not null; outer = outer.ContainingType) name = outer.MetadataName + "+" + name;
        return symbol.ContainingNamespace.IsGlobalNamespace ? name : symbol.ContainingNamespace.ToDisplayString() + "." + name;
    }

    sealed class TypePath(string key, string path) : System.IEquatable<TypePath> {
        public string Key { get; } = key;
        public string Path { get; } = path;
        public bool Equals(TypePath? other) => other is not null && Key == other.Key && Path == other.Path;
        public override bool Equals(object? obj) => Equals(obj as TypePath);
        public override int GetHashCode() => Key.GetHashCode() ^ Path.GetHashCode();
    }
}
