using Microsoft.CodeAnalysis;

namespace Umpire.Spike.Definition;

public abstract record Relation {
    public abstract bool Holds(INamedTypeSymbol subject, INamedTypeSymbol target, CheckContext context);
}
