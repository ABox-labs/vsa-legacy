using System;

namespace Umpire.Spike.Definition;

public sealed record Element(Type Type) {
    public bool IsConcept => typeof(Concept).IsAssignableFrom(Type);

    public Concept AsConcept() => (Concept)Activator.CreateInstance(Type)!;

    public override string ToString() => Type.Name;
}
