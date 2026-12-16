using System;
using Microsoft.CodeAnalysis;

namespace Umpire.Spike.Definition;

public sealed record InGroup(Group Group, bool Same) : Relation {
    public override bool Holds(INamedTypeSymbol subject, INamedTypeSymbol target, CheckContext context) {
        var from = Group.InstanceOf(context.PathOf(subject));
        var to = Group.InstanceOf(context.PathOf(target));
        return from is not null && to is not null && (from == to) == Same;
    }

    public override string ToString() => $"in {(Same ? "the same" : "another")} {Group.GetType().Name}";
}

public static class InGroupRules {
    public static RuleBuilder InSame<T>(this RuleBuilder rule) where T : Group, new() => rule.Where(new InGroup(new T(), Same: true));

    public static RuleBuilder InOther<T>(this RuleBuilder rule) where T : Group, new() => rule.Where(new InGroup(new T(), Same: false));
}
