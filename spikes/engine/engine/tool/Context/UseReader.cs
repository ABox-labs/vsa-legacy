using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Umpire.Spike.Definition;

namespace Umpire.Spike.Tool;

public static class UseReader {
    public static IEnumerable<Use> Read(Declaration declaration) =>
        from node in declaration.Syntax.DescendantNodes(n => n == declaration.Syntax || n is not BaseTypeDeclarationSyntax)
        let symbol = Resolve(node, declaration.Model)
        from type in TypesOf(symbol)
        where !SymbolEqualityComparer.Default.Equals(type, declaration.Symbol)
        select new Use(type, declaration.Path, node.GetLocation().GetLineSpan().StartLinePosition.Line + 1);

    static ISymbol? Resolve(SyntaxNode node, SemanticModel model) => node switch {
        SimpleNameSyntax name => model.GetSymbolInfo(name).Symbol,
        ImplicitObjectCreationExpressionSyntax creation => model.GetTypeInfo(creation).Type,
        _ => null,
    };

    static IEnumerable<INamedTypeSymbol> TypesOf(ISymbol? symbol) => symbol switch {
        ITypeSymbol type => Named(type),
        ILocalSymbol local => Named(local.Type),
        IMethodSymbol method => [.. Named(method.ContainingType), .. Named(method.ReturnType)],
        IFieldSymbol field => [.. Named(field.ContainingType), .. Named(field.Type)],
        IPropertySymbol property => [.. Named(property.ContainingType), .. Named(property.Type)],
        _ => [],
    };

    static IEnumerable<INamedTypeSymbol> Named(ITypeSymbol? type) => type switch {
        IArrayTypeSymbol array => Named(array.ElementType),
        INamedTypeSymbol { TypeKind: TypeKind.Error } => [],
        INamedTypeSymbol named => [named.OriginalDefinition, .. named.TypeArguments.SelectMany(Named)],
        _ => [],
    };
}
