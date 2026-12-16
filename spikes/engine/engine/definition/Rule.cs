using System.Collections.Generic;

namespace Umpire.Spike.Definition;

public abstract class Rule {
    public Selector Subject { get; private set; } = null!;
    public Selector Target { get; private set; } = null!;

    public abstract IEnumerable<Finding> Check(CheckContext context);

    internal Rule With(Selector subject, Selector target) {
        (Subject, Target) = (subject, target);
        return this;
    }

    protected abstract string Verb { get; }

    public override string ToString() => $"{Subject} {Verb} {Target}";
}
