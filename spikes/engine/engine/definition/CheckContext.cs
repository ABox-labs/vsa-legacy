using System.Collections.Generic;
using Microsoft.CodeAnalysis;

namespace Umpire.Spike.Definition;

public sealed record Use(INamedTypeSymbol Target, string Path, int Line);

public sealed class CheckContext(IReadOnlyList<INamedTypeSymbol> types, IReadOnlyDictionary<string, string> paths, IReadOnlyDictionary<INamedTypeSymbol, IReadOnlyList<Use>> uses, INamedTypeSymbol? subject = null) {
    public IReadOnlyList<INamedTypeSymbol> Types => types;

    public INamedTypeSymbol? Subject => subject;

    public CheckContext About(INamedTypeSymbol type) => new(types, paths, uses, type);

    public string? PathOf(INamedTypeSymbol type) => paths.GetValueOrDefault(Symbols.Key(type));

    public IReadOnlyList<Use> UsesOf(INamedTypeSymbol type) => uses.GetValueOrDefault(type) ?? [];
}
