using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Rules;

public static class Rule {
    public static For For<T>() => new(typeof(T));
}

public sealed record For(Type From) {
    public Denies Denies<T>() => new(From, typeof(T));
}

// The statement makes this record: its data (two types) and its logic (Check).
public sealed record Denies(Type From, Type To) {
    public IEnumerable<string> Check(Compilation compilation) {
        // The bridge: a System.Type of the loaded DLL → the symbol of the same type in the compile.
        var from = compilation.GetTypeByMetadataName(From.FullName!)!;
        var to = compilation.GetTypeByMetadataName(To.FullName!)!;

        foreach (var tree in compilation.SyntaxTrees) {
            var model = compilation.GetSemanticModel(tree);
            foreach (var declaration in tree.GetRoot().DescendantNodes().OfType<TypeDeclarationSyntax>()) {
                if (model.GetDeclaredSymbol(declaration) is not INamedTypeSymbol self || !Is(self, from)) continue;
                foreach (var node in declaration.DescendantNodes()) {
                    var used = node switch {
                        SimpleNameSyntax name => model.GetSymbolInfo(name).Symbol,
                        _ => null,
                    };
                    // A name gives a type, or a member whose type (or return type) is used.
                    ITypeSymbol? usedType = used switch {
                        ITypeSymbol type => type,
                        ILocalSymbol local => local.Type,
                        IMethodSymbol method => method.ReturnType,
                        _ => null,
                    };
                    if (usedType is not null && Is(usedType, to))
                        yield return $"{Path.GetFileName(tree.FilePath)}({node.GetLocation().GetLineSpan().StartLinePosition.Line + 1}): {self.Name} uses {usedType.Name}: {From.Name} must not use {To.Name}";
                }
            }
        }
    }

    // "T or a child of T": the base chain and the interfaces.
    static bool Is(ITypeSymbol type, INamedTypeSymbol root) {
        for (var t = type; t is not null; t = t.BaseType)
            if (SymbolEqualityComparer.Default.Equals(t.OriginalDefinition, root)) return true;
        return type.AllInterfaces.Any(i => SymbolEqualityComparer.Default.Equals(i.OriginalDefinition, root));
    }
}
