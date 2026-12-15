using Microsoft.CodeAnalysis;
using Umpire.Spike.Definition;
using Umpire.Spike.Facts;

namespace Umpire.Spike.Binding;

public sealed class Bindings(Compilation compilation, IReadOnlyList<TypeFact> types) {
    readonly Dictionary<ISymbol, TypeFact> byType = types.ToDictionary(t => (ISymbol)t.Symbol, SymbolEqualityComparer.Default);

    public IReadOnlyList<TypeFact> Types => types;

    public IEnumerable<TypeFact> TypesOf(Element element) => types.Where(type => Matches(type.Symbol, element));

    public IEnumerable<Element> ConceptsOf(TypeFact type, IEnumerable<Element> concepts) => concepts.Where(concept => Matches(type.Symbol, concept));

    public bool Matches(INamedTypeSymbol symbol, Element element) =>
        element.IsConcept ? Matches(symbol, element.AsConcept()) : symbol.IsOrDerivesFrom(Symbol(element.Type));

    bool Matches(INamedTypeSymbol symbol, Concept concept) =>
        (concept.Folder is not { } folder || PathOf(symbol)?.StartsWith(folder + "/") == true)
        && concept.OfTypes.All(type => symbol.IsOrDerivesFrom(Symbol(type)))
        && symbol.Name.StartsWith(concept.NameStartsWith)
        && symbol.Name.EndsWith(concept.NameEndsWith);

    string? PathOf(INamedTypeSymbol symbol) => byType.GetValueOrDefault(symbol)?.Path;

    INamedTypeSymbol? Symbol(Type type) => compilation.GetTypeByMetadataName(type.FullName!);
}
