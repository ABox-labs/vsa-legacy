using System;
using Microsoft.CodeAnalysis;

namespace Umpire.Spike.Definition;

public sealed record OfType(Type Base) : Selector {
    public override bool Matches(INamedTypeSymbol type, CheckContext context) => Symbols.IsOrDerivesFrom(type, Base);

    public override string ToString() => $"of type {Base.Name.Split('`')[0]}";
}

public static class OfTypeRules {
    public static RuleBuilder OfType<T>(this RuleBuilder rule) => rule.Where(new OfType(typeof(T)));
}
