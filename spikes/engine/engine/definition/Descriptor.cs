using System.Collections.Generic;

namespace Umpire.Spike.Definition;

public abstract class Descriptor(Selector first) {
    public Scope Target { get; } = new(first);

    public abstract IEnumerable<Finding> Check(Rule rule, CheckContext context);

    protected abstract string Verb { get; }

    public override string ToString() => $"{Verb} {Target}";
}
