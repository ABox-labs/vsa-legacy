using System;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace Umpire.Spike.Definition;

public sealed record IsConcept(Type ConceptType) : Selector {
    readonly Concept concept = (Concept)Activator.CreateInstance(ConceptType)!;

    public override bool Matches(INamedTypeSymbol symbol, CheckContext context) =>
        (concept.Folder is not { } folder || folder == "" || context.PathOf(symbol)?.StartsWith(folder + "/") == true)
        && concept.OfTypes.All(baseType => Symbols.IsOrDerivesFrom(symbol, baseType))
        && symbol.Name.StartsWith(concept.NameStartsWith)
        && symbol.Name.EndsWith(concept.NameEndsWith)
        && (concept.Assembly == "" || symbol.ContainingAssembly?.Name == concept.Assembly)
        && (concept.Namespace == "" || symbol.ContainingNamespace.ToDisplayString() == concept.Namespace);

    public override string ToString() => ConceptType.Name;
}
