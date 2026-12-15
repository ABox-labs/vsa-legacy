using System.Collections.Generic;
using System.Linq;
using Umpire.Spike.Binding;
using Umpire.Spike.Definition;

namespace Umpire.Spike.Checking;

public static class Checker {
    public static IReadOnlyList<Finding> Check(IReadOnlyList<IRule> rules, Bindings bindings) =>
        [.. rules.SelectMany(rule => rule.Check(bindings)).Distinct()];
}
