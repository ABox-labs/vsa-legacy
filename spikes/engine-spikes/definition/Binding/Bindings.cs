using System.Collections.Generic;
using System.Linq;
using Umpire.Spike.Definition;
using Umpire.Spike.Facts;

namespace Umpire.Spike.Binding;

public sealed class Bindings(IReadOnlyList<TypeFact> types) {
    readonly Dictionary<string, TypeFact> byKey = types.ToDictionary(t => t.Key);

    public IReadOnlyList<TypeFact> Types => types;

    public IEnumerable<TypeFact> TypesOf(Element element) => types.Where(type => Matches(type.Key, element));

    public IEnumerable<Element> ConceptsOf(TypeFact type, IEnumerable<Element> concepts) => concepts.Where(concept => Matches(type.Key, concept));

    public bool Matches(string key, Element element) =>
        element.IsConcept ? Matches(key, element.AsConcept()) : IsOrDerivesFrom(key, TypeKeys.Of(element.Type));

    bool Matches(string key, Concept concept) =>
        (concept.Folder is not { } folder || byKey.GetValueOrDefault(key)?.Path.StartsWith(folder + "/") == true)
        && concept.OfTypes.All(type => IsOrDerivesFrom(key, TypeKeys.Of(type)))
        && TypeKeys.Short(key).StartsWith(concept.NameStartsWith)
        && TypeKeys.Short(key).EndsWith(concept.NameEndsWith);

    bool IsOrDerivesFrom(string key, string root) => key == root || byKey.GetValueOrDefault(key)?.Bases.Contains(root) == true;
}
