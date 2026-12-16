using System.Collections.Generic;

namespace Umpire.Spike.Definition;

public sealed record Rule(Selection Subject, RuleKind Kind, Selection Target, Relations Relations) {
    public IEnumerable<Finding> Check(CheckContext context) => Kind.Check(this, context);

    public override string ToString() => $"{Subject} {Kind} {Target}{Relations}";
}
