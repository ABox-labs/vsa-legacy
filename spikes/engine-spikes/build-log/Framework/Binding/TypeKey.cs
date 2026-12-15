using System;
using Microsoft.CodeAnalysis;

namespace Umpire.Spike.Binding;

public static class TypeKey {
    public static string Of(Type type) => type.FullName!;

    public static string Of(INamedTypeSymbol symbol) {
        var name = symbol.MetadataName;
        for (var outer = symbol.ContainingType; outer is not null; outer = outer.ContainingType) name = $"{outer.MetadataName}+{name}";
        return symbol.ContainingNamespace is { IsGlobalNamespace: false } space ? $"{space.ToDisplayString()}.{name}" : name;
    }
}
