using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace Umpire.Spike.Definition;

public sealed class Selection(Selector first) {
    readonly List<Selector> selectors = [first];
    readonly List<Filter> filters = [];

    public void Add(Selector selector) => selectors.Add(selector);

    public void Add(Filter filter) => filters.Add(filter);

    public bool Matches(INamedTypeSymbol type, CheckContext context) =>
        selectors.Any(selector => selector.Matches(type, context)) && filters.All(filter => filter.Matches(type, context));

    public override string ToString() => string.Join(", ", selectors) + string.Concat(filters.Select(filter => " " + filter));
}
