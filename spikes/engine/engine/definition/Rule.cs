using System.Collections.Generic;
using System.Linq;

namespace Umpire.Spike.Definition;

public enum Verdict { Uses, Denies }

public sealed record Rule(Selection Subject, Verdict Verdict, Selection Target) {
    public IEnumerable<Finding> Check(CheckContext context) => Verdict switch {
        Verdict.Denies =>
            from type in context.Types
            where Subject.Matches(type, context)
            from use in context.UsesOf(type)
            where Target.Matches(use.Target, context)
            select new Finding(type.Name, use.Path, use.Line, $"uses {use.Target.Name}: {Subject} must not use {Target}"),
        _ => [],
    };

    public override string ToString() => $"{Subject} {Verdict.ToString().ToLowerInvariant()} {Target}";
}
