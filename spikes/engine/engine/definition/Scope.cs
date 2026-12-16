using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace Umpire.Spike.Definition;

public sealed class Scope(Selector first) {
    readonly List<Selector> names = [first];
    readonly List<Selector> selectors = [];

    public void Also(Selector name) => names.Add(name);

    public void Add(Selector selector) => selectors.Add(selector);

    public bool Matches(INamedTypeSymbol symbol, CheckContext context) =>
        names.Any(name => name.Matches(symbol, context)) && selectors.All(selector => selector.Matches(symbol, context));

    public override string ToString() => string.Join(", ", names) + string.Concat(selectors.Select(selector => " " + selector));
}
