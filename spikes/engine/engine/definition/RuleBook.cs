using System;
using System.Collections.Generic;

namespace Umpire.Spike.Definition;

public sealed class RuleBook {
    readonly List<Rule> rules = [];

    public IReadOnlyList<Rule> Rules => rules;

    public Rule For<T>() => For(typeof(T));

    public Rule For(Type typeOrConcept) {
        var rule = new Rule(Selector.Of(typeOrConcept));
        rules.Add(rule);
        return rule;
    }
}
