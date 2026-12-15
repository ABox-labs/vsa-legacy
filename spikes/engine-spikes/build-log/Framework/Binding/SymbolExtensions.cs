using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace Umpire.Spike.Binding;

public static class SymbolExtensions {
    public static bool IsOrDerivesFrom(this INamedTypeSymbol symbol, string key) =>
        Chain(symbol).Any(t => TypeKey.Of(t.OriginalDefinition) == key) || symbol.AllInterfaces.Any(i => TypeKey.Of(i.OriginalDefinition) == key);

    static IEnumerable<INamedTypeSymbol> Chain(INamedTypeSymbol symbol) {
        for (var type = symbol; type is not null; type = type.BaseType) yield return type;
    }
}
