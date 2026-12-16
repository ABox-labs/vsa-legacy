using System;
using Microsoft.CodeAnalysis;

namespace Umpire.Spike.Definition;

public sealed record Under(Type Concept) : Selector {
    readonly Selector scope = Selector.Of(Concept);

    public override bool Matches(INamedTypeSymbol type, CheckContext context) => scope.Matches(type, context);

    public override string ToString() => $"under {scope}";
}

public static class UnderRules {
    public static RuleBuilder Under<T>(this RuleBuilder rule) where T : Concept => rule.Where(new Under(typeof(T)));
}
