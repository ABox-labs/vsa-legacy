using System.Collections.Generic;

namespace Umpire.Spike.Definition;

public abstract record RuleKind {
    public abstract IEnumerable<Finding> Check(Rule rule, CheckContext context);
}
