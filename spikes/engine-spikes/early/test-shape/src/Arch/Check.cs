namespace Spike.Arch;

public static class Umpire {
    // Define → read facts → Bind → Check, in the test process. Errors of the fact source stop the check.
    public static CheckResult Check<TDefinition>(IFactSource source) where TDefinition : Definition, new() {
        var definition = new TDefinition();
        var facts = source.Read();
        if (facts.Errors.Count > 0)
            throw new InvalidOperationException("The fact source has errors, so the check stops:\n" + string.Join("\n", facts.Errors));
        var architecture = Architecture.Bind(definition.Root, facts.Types);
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
