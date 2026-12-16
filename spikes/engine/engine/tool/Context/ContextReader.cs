using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Umpire.Spike.Definition;

namespace Umpire.Spike.Tool;

public static class ContextReader {
    public static CheckContext Read(IReadOnlyList<Compilation> compilations, string root) {
        var declarations = (
            from compilation in compilations
            from tree in compilation.SyntaxTrees
            let model = compilation.GetSemanticModel(tree)
            let path = Path.GetRelativePath(root, tree.FilePath).Replace('\\', '/')
            from syntax in tree.GetRoot().DescendantNodes().OfType<BaseTypeDeclarationSyntax>()
            let symbol = model.GetDeclaredSymbol(syntax) as INamedTypeSymbol
            where symbol is not null
            select new Declaration(symbol, syntax, model, path)).ToList();

        var paths = declarations.GroupBy(declaration => Symbols.Key(declaration.Symbol)).ToDictionary(group => group.Key, group => group.First().Path);
        foreach (var (key, path) in compilations.SelectMany(ReferencePaths.Read)) paths.TryAdd(key, path);

        var uses = new Dictionary<INamedTypeSymbol, IReadOnlyList<Use>>(SymbolEqualityComparer.Default);
        foreach (var group in declarations.GroupBy(declaration => declaration.Symbol, SymbolEqualityComparer.Default))
            uses[(INamedTypeSymbol)group.Key!] = [.. group.SelectMany(UseReader.Read)];

        return new CheckContext([.. uses.Keys], paths, uses);
    }
}

public sealed record Declaration(INamedTypeSymbol Symbol, BaseTypeDeclarationSyntax Syntax, SemanticModel Model, string Path);
