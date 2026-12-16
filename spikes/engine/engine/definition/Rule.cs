using System;
using System.Collections.Generic;

namespace Umpire.Spike.Definition;

public sealed class Rule(Selector first) {
    public Scope Subject { get; } = new(first);

    public Descriptor? Descriptor { get; private set; }

    public TDescriptor Then<TDescriptor>(TDescriptor descriptor) where TDescriptor : Descriptor {
        Descriptor = descriptor;
        return descriptor;
    }

    public IEnumerable<Finding> Check(CheckContext context) =>
        Descriptor?.Check(this, context) ?? throw new InvalidOperationException($"The rule for {Subject} has no descriptor, for example Denies.");

    public override string ToString() => $"{Subject} {Descriptor}";
}
