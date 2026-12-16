using Microsoft.CodeAnalysis;

namespace Umpire.Spike.Definition;

public abstract record Filter {
    public abstract bool Matches(INamedTypeSymbol type, CheckContext context);
}
