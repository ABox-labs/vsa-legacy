using System;

namespace Umpire.Spike.Definition;

public sealed class RuleBuilder {
    Selector subject;
    Selector? target;
    Relation relation = Relation.Always;
    Rule? rule;

    internal RuleBuilder(Type typeOrConcept) => subject = Selector.Of(typeOrConcept);

    public RuleBuilder And<T>() => And(typeof(T));

    public RuleBuilder And(Type typeOrConcept) => Change(side => side.Widen(Selector.Of(typeOrConcept)));

    public RuleBuilder Where(Selector selector) => Change(side => side.Narrow(selector));

    public RuleBuilder Where(Relation value) {
        relation = relation.Narrow(value);
        return this;
    }

    public RuleBuilder Is(Rule value, Type targetTypeOrConcept) {
        rule = value;
        target = Selector.Of(targetTypeOrConcept);
        return this;
    }

    internal Rule Build() =>
        rule is not null && target is not null
            ? rule.With(subject, target, relation)
            : throw new InvalidOperationException($"The rule for {subject} has no rule, for example Denies.");

    RuleBuilder Change(Func<Selector, Selector> change) {
        if (target is null) subject = change(subject);
        else target = change(target);
        return this;
    }
}
