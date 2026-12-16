using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace Umpire.Spike.Definition;

public abstract record Relation {
    public static readonly Relation Always = new AllRelations([]);

    public abstract bool Holds(INamedTypeSymbol subject, INamedTypeSymbol target, CheckContext context);

    public Relation Narrow(Relation other) => new AllRelations([.. (this as AllRelations)?.Parts ?? [this], other]);
}

public sealed record AllRelations(IReadOnlyList<Relation> Parts) : Relation {
    public override bool Holds(INamedTypeSymbol subject, INamedTypeSymbol target, CheckContext context) =>
        Parts.All(part => part.Holds(subject, target, context));

    public override string ToString() => string.Concat(Parts.Select(part => " " + part));
}
