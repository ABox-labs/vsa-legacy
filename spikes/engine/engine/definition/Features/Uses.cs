using System;
using System.Collections.Generic;

namespace Umpire.Spike.Definition;

public sealed class Uses : Rule {
    public override IEnumerable<Finding> Check(CheckContext context) => [];

    protected override string Verb => "may use";
}

public static class UsesRules {
    public static RuleBuilder Uses<T>(this RuleBuilder rule) => rule.Uses(typeof(T));

    public static RuleBuilder Uses(this RuleBuilder rule, Type typeOrConcept) => rule.Is(new Uses(), typeOrConcept);
}
