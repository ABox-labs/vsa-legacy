using Microsoft.CodeAnalysis;

namespace Umpire.Spike.Definition;

public sealed record InGroup(Group Group, bool Same) : Selector {
    public override bool Matches(INamedTypeSymbol type, CheckContext context) {
        var subject = context.Subject is { } about ? Group.InstanceOf(context.PathOf(about)) : null;
        var target = Group.InstanceOf(context.PathOf(type));
        return subject is not null && target is not null && (subject == target) == Same;
    }

    public override string ToString() => $"in {(Same ? "the same" : "another")} {Group.GetType().Name}";
}

public static class InGroupRules {
    public static RuleBuilder InSame<T>(this RuleBuilder rule) where T : Group, new() => rule.Where(new InGroup(new T(), Same: true));

    public static RuleBuilder InOther<T>(this RuleBuilder rule) where T : Group, new() => rule.Where(new InGroup(new T(), Same: false));
}
