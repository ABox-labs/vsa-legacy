using System.Collections.Generic;
using System.Linq;
using Umpire.Spike.Binding;
using Umpire.Spike.Checking;

namespace Umpire.Spike.Definition;

public sealed record DeniesRule(Element Subject, IReadOnlyList<Element> Targets) : IRule {
    public IEnumerable<Finding> Check(Bindings bindings) =>
        from type in bindings.TypesOf(Subject)
        from use in type.Uses
        where Targets.Any(target => bindings.Matches(use.Target, target))
        select new Finding(type.Name, use.Path, use.Line, $"uses {TypeKeys.Short(use.Target)}: {Subject} must not use {string.Join(", ", Targets)}");
}
