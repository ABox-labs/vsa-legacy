using System;

namespace Umpire.Spike.Definition;

public sealed class RuleBuilder {
    readonly Selection subject;
    readonly Selection target = new();
    Selection current;
    Verdict? verdict;

    internal RuleBuilder(Type typeOrConcept) {
        subject = new Selection().Add(typeOrConcept);
        current = subject;
    }

    public RuleBuilder And<T>() => And(typeof(T));

    public RuleBuilder And(Type typeOrConcept) {
        current.Add(typeOrConcept);
        return this;
    }

    public RuleBuilder Under<T>() => Under(typeof(T));

    public RuleBuilder Under(Type concept) {
        current.Under(concept);
        return this;
    }

    public RuleBuilder Uses<T>() => Target(Verdict.Uses, typeof(T));

    public RuleBuilder Uses(Type typeOrConcept) => Target(Verdict.Uses, typeOrConcept);

    public RuleBuilder Denies<T>() => Target(Verdict.Denies, typeof(T));

    public RuleBuilder Denies(Type typeOrConcept) => Target(Verdict.Denies, typeOrConcept);

    internal Rule Build() => new(subject, verdict ?? throw new InvalidOperationException($"The rule for {subject} has no Uses or Denies."), target);

    RuleBuilder Target(Verdict value, Type typeOrConcept) {
        verdict = value;
        current = target.Add(typeOrConcept);
        return this;
    }
}
