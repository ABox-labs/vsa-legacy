using System;

namespace Umpire.Spike.Definition;

public sealed class Subject(RuleBook book, Element element) {
    public Denial Denies<T>() => Denies(typeof(T));

    public Denial Denies(Type type) => new(book, element, new Element(type));
}
