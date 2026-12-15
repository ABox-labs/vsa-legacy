using Umpire.Spike.Binding;
using Umpire.Spike.Compile;
using Umpire.Spike.Definition;
using Umpire.Spike.Facts;

namespace Umpire.Spike.Checking;

public sealed class CheckRun(Architecture architecture, string project, Action<string> step) {
    public CheckResult Run() {
        var rules = architecture.Build();
        step("definition");
        var compilation = ProjectCompiler.Compile(project);
        step("compile");
        var types = FactReader.Read(compilation, Path.GetDirectoryName(project)!);
        step("facts");
        var bindings = new Bindings(compilation, types);
        var findings = rules.SelectMany(rule => rule.Check(bindings)).Distinct().ToList();
        step("check");
        return new CheckResult(bindings, rules, findings);
    }
}
