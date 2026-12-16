using System.Collections.Generic;

namespace Umpire.Spike.Definition;

public abstract class Rule {
    public Selector Subject { get; private set; } = null!;
    public Selector Target { get; private set; } = null!;
    public Relation Relation { get; private set; } = Relation.Always;

    public abstract IEnumerable<Finding> Check(CheckContext context);

    internal Rule With(Selector subject, Selector target, Relation relation) {
        (Subject, Target, Relation) = (subject, target, relation);
        return this;
    }

    protected abstract string Verb { get; }

    public override string ToString() => $"{Subject} {Verb} {Target}{Relation}";
}
