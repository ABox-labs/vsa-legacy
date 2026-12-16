using System;
using System.Collections.Generic;
using System.Linq;

namespace Umpire.Spike.Definition;

public sealed record Denies : RuleKind {
    public override IEnumerable<Finding> Check(Rule rule, CheckContext context) =>
        from type in context.Types
        where rule.Subject.Matches(type, context)
        from use in context.UsesOf(type)
        where rule.Target.Matches(use.Target, context) && rule.Relations.Hold(type, use.Target, context)
        select new Finding(type.Name, use.Path, use.Line, $"uses {use.Target.Name}: {rule}");

    public override string ToString() => "must not use";
}

public static class DeniesRules {
    public static RuleBuilder Denies<T>(this RuleBuilder rule) => rule.Denies(typeof(T));

    public static RuleBuilder Denies(this RuleBuilder rule, Type typeOrConcept) => rule.With(new Denies(), typeOrConcept);
}
