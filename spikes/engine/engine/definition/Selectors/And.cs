using System;

namespace Umpire.Spike.Definition;

public static class AndSteps {
    public static Rule And<T>(this Rule rule) => rule.And(typeof(T));

    public static Rule And(this Rule rule, Type typeOrConcept) {
        rule.Subject.Also(Selector.Of(typeOrConcept));
        return rule;
    }

    public static Descriptor And<T>(this Descriptor descriptor) => descriptor.And(typeof(T));

    public static Descriptor And(this Descriptor descriptor, Type typeOrConcept) {
        descriptor.Target.Also(Selector.Of(typeOrConcept));
        return descriptor;
    }
}
