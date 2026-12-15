using System;
using System.Collections.Generic;

namespace Umpire.Spike.Definition;

public sealed class Denial {
    readonly List<Element> targets;

    internal Denial(RuleBook book, Element subject, Element target) {
        targets = [target];
        book.Add(() => new DeniesRule(subject, targets));
    }

    public Denial And<T>() => And(typeof(T));

    public Denial And(Type type) {
        targets.Add(new Element(type));
        return this;
    }
}
