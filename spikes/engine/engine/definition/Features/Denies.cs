using System;
using System.Collections.Generic;
using System.Linq;

namespace Umpire.Spike.Definition;

public sealed class Denies : Rule {
    public override IEnumerable<Finding> Check(CheckContext context) =>
        from type in context.Types
        where Subject.Matches(type, context)
        from use in context.UsesOf(type)
        where Target.Matches(use.Target, context) && Relation.Holds(type, use.Target, context)
        select new Finding(type.Name, use.Path, use.Line, $"uses {use.Target.Name}: {this}");

    protected override string Verb => "must not use";
}

public static class DeniesRules {
    public static RuleBuilder Denies<T>(this RuleBuilder rule) => rule.Denies(typeof(T));

    public static RuleBuilder Denies(this RuleBuilder rule, Type typeOrConcept) => rule.Is(new Denies(), typeOrConcept);
}
