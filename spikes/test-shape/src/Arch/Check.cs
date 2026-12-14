using System.Reflection;

namespace Spike.Arch;

public static class Umpire {
    // Define → Bind → Check, in the test process.
    public static CheckResult Check<TDefinition>(params Assembly[] assemblies) where TDefinition : Definition, new() {
        var definition = new TDefinition();
        var architecture = Architecture.Bind(definition.Root, assemblies);
        var findings = definition.RuleList.SelectMany(rule => rule.Check(architecture)).ToList();
        return new CheckResult(architecture, findings);
    }
}

public sealed record CheckResult(Architecture Architecture, IReadOnlyList<Finding> Findings) {
    public void ShouldHaveNoFindings() {
        if (Findings.Count > 0)
            throw new InvalidOperationException("Architecture findings:\n" + string.Join("\n", Findings));
    }
}
