using System;
using System.Collections.Generic;

namespace Umpire.Spike.Definition;

public sealed class UseDescriptor(Type target) : Descriptor(Selector.Of(target)) {
    public override IEnumerable<Finding> Check(Rule rule, CheckContext context) => [];

    protected override string Verb => "may use";
}

public static class UseSteps {
    public static UseDescriptor Uses<T>(this Rule rule) => rule.Uses(typeof(T));

    public static UseDescriptor Uses(this Rule rule, Type typeOrConcept) => rule.Then(new UseDescriptor(typeOrConcept));
}
