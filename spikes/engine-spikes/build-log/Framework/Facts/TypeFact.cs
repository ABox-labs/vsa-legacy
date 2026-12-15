using System.Collections.Generic;
using Microsoft.CodeAnalysis;

namespace Umpire.Spike.Facts;

public sealed record TypeFact(INamedTypeSymbol Symbol, string Path, IReadOnlyList<Use> Uses) {
    public string Name => Symbol.Name;
}
