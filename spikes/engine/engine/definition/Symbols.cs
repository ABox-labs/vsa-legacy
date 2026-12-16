using System;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace Umpire.Spike.Definition;

public static class Symbols {
    public static string Key(INamedTypeSymbol type) {
        var name = type.MetadataName;
        for (var outer = type.ContainingType; outer is not null; outer = outer.ContainingType) name = $"{outer.MetadataName}+{name}";
        return type.ContainingNamespace is { IsGlobalNamespace: false } space ? $"{space.ToDisplayString()}.{name}" : name;
    }

    public static bool IsOrDerivesFrom(INamedTypeSymbol type, Type root) {
        var key = root.FullName;
        return Key(type) == key
            || Bases(type).Any(baseType => Key(baseType.OriginalDefinition) == key);
    }

    static System.Collections.Generic.IEnumerable<INamedTypeSymbol> Bases(INamedTypeSymbol type) {
        for (var baseType = type.BaseType; baseType is not null; baseType = baseType.BaseType) yield return baseType;
        foreach (var face in type.AllInterfaces) yield return face;
    }
}
