using System;
using System.Collections.Generic;
using System.Linq;

namespace Umpire.Spike.Definition;

public sealed class DenyDescriptor(Type target) : Descriptor(Selector.Of(target)) {
    public override IEnumerable<Finding> Check(Rule rule, CheckContext context) =>
        from symbol in context.Types
        where rule.Subject.Matches(symbol, context)
        from use in context.UsesOf(symbol)
        where Target.Matches(use.Target, context.About(symbol))
        select new Finding(symbol.Name, use.Path, use.Line, $"uses {use.Target.Name}: {rule}");

    protected override string Verb => "must not use";
}

public static class DenySteps {
    public static DenyDescriptor Denies<T>(this Rule rule) => rule.Denies(typeof(T));

    public static DenyDescriptor Denies(this Rule rule, Type typeOrConcept) => rule.Then(new DenyDescriptor(typeOrConcept));
}
