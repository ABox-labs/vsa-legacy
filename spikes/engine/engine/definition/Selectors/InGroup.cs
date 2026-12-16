using Microsoft.CodeAnalysis;

namespace Umpire.Spike.Definition;

public sealed record InGroupSelector(Group Group, bool Same) : Selector {
    public override bool Matches(INamedTypeSymbol symbol, CheckContext context) =>
        context.Subject is { } subject
        && Group.InstanceOf(context.PathOf(subject)) is { } from
        && Group.InstanceOf(context.PathOf(symbol)) is { } to
        && (from == to) == Same;

    public override string ToString() => $"in {(Same ? "the same" : "another")} {Group.GetType().Name}";
}

public static class InGroupSteps {
    public static Descriptor InSame<T>(this Descriptor descriptor) where T : Group, new() {
        descriptor.Target.Add(new InGroupSelector(new T(), Same: true));
        return descriptor;
    }

    public static Descriptor InOther<T>(this Descriptor descriptor) where T : Group, new() {
        descriptor.Target.Add(new InGroupSelector(new T(), Same: false));
        return descriptor;
    }
}
