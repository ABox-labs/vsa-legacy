using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace Umpire.Spike.Definition;

public sealed class Relations {
    readonly List<Relation> relations = [];

    public void Add(Relation relation) => relations.Add(relation);

    public bool Hold(INamedTypeSymbol subject, INamedTypeSymbol target, CheckContext context) =>
        relations.All(relation => relation.Holds(subject, target, context));

    public override string ToString() => string.Concat(relations.Select(relation => " " + relation));
}
