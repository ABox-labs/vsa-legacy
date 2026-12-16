using System;
using Microsoft.CodeAnalysis;

namespace Umpire.Spike.Definition;

public sealed record UnderSelector(Type Concept) : Selector {
    readonly IsConcept scope = new(Concept);

    public override bool Matches(INamedTypeSymbol symbol, CheckContext context) => scope.Matches(symbol, context);

    public override string ToString() => $"under {Concept.Name}";
}

public static class UnderSteps {
    public static Rule Under<T>(this Rule rule) where T : Concept {
        rule.Subject.Add(new UnderSelector(typeof(T)));
        return rule;
    }

    public static Descriptor Under<T>(this Descriptor descriptor) where T : Concept {
        descriptor.Target.Add(new UnderSelector(typeof(T)));
        return descriptor;
    }
}
