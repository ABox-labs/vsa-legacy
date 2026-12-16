using System;
using System.Collections.Generic;
using System.Linq;

namespace Umpire.Spike.Definition;

public sealed class RuleBook {
    readonly List<Func<IRule>> rules = [];

    public IReadOnlyList<IRule> Rules => [.. rules.Select(make => make())];

    public Subject For<T>() => For(typeof(T));

    public Subject For(Type type) => new(this, new Element(type));

    internal void Add(Func<IRule> rule) => rules.Add(rule);
}
