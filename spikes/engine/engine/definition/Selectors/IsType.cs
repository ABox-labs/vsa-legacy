using System;
using Microsoft.CodeAnalysis;

namespace Umpire.Spike.Definition;

public sealed record IsType(Type Type) : Selector {
    public override bool Matches(INamedTypeSymbol symbol, CheckContext context) => Symbols.IsOrDerivesFrom(symbol, Type);

    public override string ToString() => Type.Name.Split('`')[0];
}
