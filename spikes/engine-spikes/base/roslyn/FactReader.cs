using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Umpire.Spike.Facts;

namespace Umpire.Spike.Roslyn;

public static class FactReader {
    public static IReadOnlyList<TypeFact> Read(IEnumerable<Compilation> compilations, string root) =>
        [.. Parts(compilations, root).Concat(compilations.SelectMany(ReferencePaths.Read)).GroupBy(part => part.Key).Select(Merge)];

    static TypeFact Merge(IGrouping<string, TypeFact> parts) =>
        parts.First() with { Uses = [.. parts.SelectMany(part => part.Uses)] };

    static IEnumerable<TypeFact> Parts(IEnumerable<Compilation> compilations, string root) =>
        from compilation in compilations
            from tree in compilation.SyntaxTrees
            let model = compilation.GetSemanticModel(tree)
            let path = System.IO.Path.GetRelativePath(root, tree.FilePath).Replace('\\', '/')
            from declaration in tree.GetRoot().DescendantNodes().OfType<BaseTypeDeclarationSyntax>()
            let symbol = model.GetDeclaredSymbol(declaration) as INamedTypeSymbol
            where symbol is not null
            select new TypeFact(TypeKey.Of(symbol), symbol.Name, symbol.ContainingAssembly.Name, path, Bases(symbol), [.. UseReader.Read(declaration, model, symbol, path)]);

    public static IReadOnlyList<string> Bases(INamedTypeSymbol symbol) {
        var bases = new List<string>();
        for (var type = symbol.BaseType; type is not null; type = type.BaseType) bases.Add(TypeKey.Of(type.OriginalDefinition));
        bases.AddRange(symbol.AllInterfaces.Select(i => TypeKey.Of(i.OriginalDefinition)));
        return bases;
    }
}
