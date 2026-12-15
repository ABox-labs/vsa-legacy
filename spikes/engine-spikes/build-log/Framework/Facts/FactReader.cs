using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Umpire.Spike.Facts;

public static class FactReader {
    public static IReadOnlyList<TypeFact> Read(Compilation compilation, string root) =>
        [.. from tree in compilation.SyntaxTrees
            let model = compilation.GetSemanticModel(tree)
            let path = System.IO.Path.GetRelativePath(root, tree.FilePath).Replace('\\', '/')
            from declaration in tree.GetRoot().DescendantNodes().OfType<BaseTypeDeclarationSyntax>()
            let symbol = model.GetDeclaredSymbol(declaration) as INamedTypeSymbol
            where symbol is not null
            select new TypeFact(symbol, path, [.. UseReader.Read(declaration, model, symbol, path)])];
}
