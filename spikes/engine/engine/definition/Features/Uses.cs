using System;
using System.Collections.Generic;

namespace Umpire.Spike.Definition;

public sealed record Uses : RuleKind {
    public override IEnumerable<Finding> Check(Rule rule, CheckContext context) => [];

    public override string ToString() => "may use";
}

public static class UsesRules {
    public static RuleBuilder Uses<T>(this RuleBuilder rule) => rule.Uses(typeof(T));

    public static RuleBuilder Uses(this RuleBuilder rule, Type typeOrConcept) => rule.With(new Uses(), typeOrConcept);
}
