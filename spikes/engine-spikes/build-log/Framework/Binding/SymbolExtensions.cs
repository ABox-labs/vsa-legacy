using Microsoft.CodeAnalysis;

namespace Umpire.Spike.Binding;

public static class SymbolExtensions {
    public static bool IsOrDerivesFrom(this INamedTypeSymbol symbol, INamedTypeSymbol? root) =>
        root is not null && (Chain(symbol).Any(t => Same(t, root)) || symbol.AllInterfaces.Any(i => Same(i, root)));

    static IEnumerable<INamedTypeSymbol> Chain(INamedTypeSymbol symbol) {
        for (var type = symbol; type is not null; type = type.BaseType) yield return type;
    }

    static bool Same(INamedTypeSymbol a, INamedTypeSymbol b) => SymbolEqualityComparer.Default.Equals(a.OriginalDefinition, b.OriginalDefinition);
}
