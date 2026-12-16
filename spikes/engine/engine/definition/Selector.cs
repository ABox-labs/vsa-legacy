using System;
using Microsoft.CodeAnalysis;

namespace Umpire.Spike.Definition;

public abstract record Selector {
    public abstract bool Matches(INamedTypeSymbol symbol, CheckContext context);

    public static Selector Of(Type typeOrConcept) =>
        typeof(Concept).IsAssignableFrom(typeOrConcept) ? new IsConcept(typeOrConcept) : new IsType(typeOrConcept);
}
