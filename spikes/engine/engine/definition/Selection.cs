using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace Umpire.Spike.Definition;

public sealed class Selection {
    readonly List<Type> members = [];
    readonly List<Type> scopes = [];

    public Selection Add(Type typeOrConcept) {
        members.Add(typeOrConcept);
        return this;
    }

    public Selection Under(Type concept) {
        scopes.Add(concept);
        return this;
    }

    public bool Matches(INamedTypeSymbol type, CheckContext context) =>
        members.Any(member => Matches(type, member, context)) && scopes.All(scope => Matches(type, scope, context));

    public override string ToString() =>
        string.Join(", ", members.Select(member => member.Name.Split('`')[0])) + (scopes.Count == 0 ? "" : " under " + string.Join(", ", scopes.Select(scope => scope.Name)));

    static bool Matches(INamedTypeSymbol type, Type member, CheckContext context) =>
        typeof(Concept).IsAssignableFrom(member)
            ? Matches(type, (Concept)Activator.CreateInstance(member)!, context)
            : Symbols.IsOrDerivesFrom(type, member);

    static bool Matches(INamedTypeSymbol type, Concept concept, CheckContext context) =>
        (concept.Folder is not { } folder || context.PathOf(type)?.StartsWith(folder + "/") == true)
        && concept.OfTypes.All(baseType => Symbols.IsOrDerivesFrom(type, baseType))
        && type.Name.StartsWith(concept.NameStartsWith)
        && type.Name.EndsWith(concept.NameEndsWith)
        && (concept.Assembly == "" || type.ContainingAssembly?.Name == concept.Assembly)
        && (concept.Namespace == "" || type.ContainingNamespace.ToDisplayString() == concept.Namespace);
}
