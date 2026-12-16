using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace Umpire.Spike.Definition;

public abstract record Selector {
    public abstract bool Matches(INamedTypeSymbol type, CheckContext context);

    public static Selector Of(Type typeOrConcept) =>
        typeof(Concept).IsAssignableFrom(typeOrConcept) ? new ConceptSelector((Concept)Activator.CreateInstance(typeOrConcept)!) : new TypeSelector(typeOrConcept);

    public Selector Widen(Selector other) => new AnyOf([.. (this as AnyOf)?.Parts ?? [this], other]);

    public Selector Narrow(Selector other) => new AllOf([.. (this as AllOf)?.Parts ?? [this], other]);
}

public sealed record AnyOf(IReadOnlyList<Selector> Parts) : Selector {
    public override bool Matches(INamedTypeSymbol type, CheckContext context) => Parts.Any(part => part.Matches(type, context));

    public override string ToString() => string.Join(", ", Parts);
}

public sealed record AllOf(IReadOnlyList<Selector> Parts) : Selector {
    public override bool Matches(INamedTypeSymbol type, CheckContext context) => Parts.All(part => part.Matches(type, context));

    public override string ToString() => string.Join(" ", Parts);
}

public sealed record TypeSelector(Type Type) : Selector {
    public override bool Matches(INamedTypeSymbol type, CheckContext context) => Symbols.IsOrDerivesFrom(type, Type);

    public override string ToString() => Type.Name.Split('`')[0];
}

public sealed record ConceptSelector(Concept Concept) : Selector {
    public override bool Matches(INamedTypeSymbol type, CheckContext context) =>
        (Concept.Folder is not { } folder || folder == "" || context.PathOf(type)?.StartsWith(folder + "/") == true)
        && Concept.OfTypes.All(baseType => Symbols.IsOrDerivesFrom(type, baseType))
        && type.Name.StartsWith(Concept.NameStartsWith)
        && type.Name.EndsWith(Concept.NameEndsWith)
        && (Concept.Assembly == "" || type.ContainingAssembly?.Name == Concept.Assembly)
        && (Concept.Namespace == "" || type.ContainingNamespace.ToDisplayString() == Concept.Namespace);

    public override string ToString() => Concept.GetType().Name;
}
