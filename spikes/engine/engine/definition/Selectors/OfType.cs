using System;
using Microsoft.CodeAnalysis;

namespace Umpire.Spike.Definition;

public sealed record OfTypeSelector(Type Base) : Selector {
    public override bool Matches(INamedTypeSymbol symbol, CheckContext context) => Symbols.IsOrDerivesFrom(symbol, Base);

    public override string ToString() => $"of type {Base.Name.Split('`')[0]}";
}

public static class OfTypeSteps {
    public static Rule OfType<T>(this Rule rule) {
        rule.Subject.Add(new OfTypeSelector(typeof(T)));
        return rule;
    }

    public static Descriptor OfType<T>(this Descriptor descriptor) {
        descriptor.Target.Add(new OfTypeSelector(typeof(T)));
        return descriptor;
    }
}
