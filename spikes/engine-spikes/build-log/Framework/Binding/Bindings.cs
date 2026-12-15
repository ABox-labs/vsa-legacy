using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Umpire.Spike.Definition;
using Umpire.Spike.Facts;

namespace Umpire.Spike.Binding;

public sealed class Bindings(IReadOnlyList<TypeFact> types) {
    readonly Dictionary<string, TypeFact> byKey = types.ToDictionary(t => TypeKey.Of(t.Symbol));

    public IReadOnlyList<TypeFact> Types => types;

    public IEnumerable<TypeFact> TypesOf(Element element) => types.Where(type => Matches(type.Symbol, element));

    public IEnumerable<Element> ConceptsOf(TypeFact type, IEnumerable<Element> concepts) => concepts.Where(concept => Matches(type.Symbol, concept));

    public bool Matches(INamedTypeSymbol symbol, Element element) =>
        element.IsConcept ? Matches(symbol, element.AsConcept()) : symbol.IsOrDerivesFrom(TypeKey.Of(element.Type));

    bool Matches(INamedTypeSymbol symbol, Concept concept) =>
        (concept.Folder is not { } folder || PathOf(symbol)?.StartsWith(folder + "/") == true)
        && concept.OfTypes.All(type => symbol.IsOrDerivesFrom(TypeKey.Of(type)))
        && symbol.Name.StartsWith(concept.NameStartsWith)
        && symbol.Name.EndsWith(concept.NameEndsWith);

    string? PathOf(INamedTypeSymbol symbol) => byKey.GetValueOrDefault(TypeKey.Of(symbol))?.Path;
}
