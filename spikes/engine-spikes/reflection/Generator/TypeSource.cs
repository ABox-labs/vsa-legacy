using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Umpire.Spike.Generator;

public static class TypeSource {
    public static string Line(INamedTypeSymbol type, string path) =>
        $"[assembly: global::System.Reflection.AssemblyMetadata({Literal(Key(type))}, {Literal(path)})]\n";

    static string Key(INamedTypeSymbol type) {
        var name = type.MetadataName;
        for (var outer = type.ContainingType; outer is not null; outer = outer.ContainingType) name = $"{outer.MetadataName}+{name}";
        return type.ContainingNamespace.IsGlobalNamespace ? name : $"{type.ContainingNamespace.ToDisplayString()}.{name}";
    }

    static string Literal(string text) => SymbolDisplay.FormatLiteral(text, true);
}
