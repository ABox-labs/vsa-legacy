using System;

namespace Umpire.Spike.Definition;

public sealed class RuleBuilder {
    readonly Selection subject;
    readonly Relations relations = new();
    Selection current;
    Selection? target;
    RuleKind? kind;

    internal RuleBuilder(Type typeOrConcept) {
        subject = new Selection(Selector.Of(typeOrConcept));
        current = subject;
    }

    public RuleBuilder And<T>() => And(typeof(T));

    public RuleBuilder And(Type typeOrConcept) {
        current.Add(Selector.Of(typeOrConcept));
        return this;
    }

    public RuleBuilder With(Filter filter) {
        current.Add(filter);
        return this;
    }

    public RuleBuilder With(Relation relation) {
        relations.Add(relation);
        return this;
    }

    public RuleBuilder With(RuleKind value, Type targetTypeOrConcept) {
        kind = value;
        target = new Selection(Selector.Of(targetTypeOrConcept));
        current = target;
        return this;
    }

    internal Rule Build() =>
        kind is not null && target is not null
            ? new Rule(subject, kind, target, relations)
            : throw new InvalidOperationException($"The rule for {subject} has no rule kind, for example Denies.");
}
