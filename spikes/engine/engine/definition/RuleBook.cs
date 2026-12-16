using System;
using System.Collections.Generic;
using System.Linq;

namespace Umpire.Spike.Definition;

public sealed class RuleBook {
    readonly List<RuleBuilder> builders = [];

    public IReadOnlyList<Rule> Rules => [.. builders.Select(builder => builder.Build())];

    public RuleBuilder For<T>() => For(typeof(T));

    public RuleBuilder For(Type typeOrConcept) {
        var builder = new RuleBuilder(typeOrConcept);
        builders.Add(builder);
        return builder;
    }
}
