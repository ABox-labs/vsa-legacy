using System;
using System.Collections.Generic;
using System.Linq;
using Umpire.Spike.Binding;
using Umpire.Spike.Compile;
using Umpire.Spike.Definition;
using Umpire.Spike.Facts;

namespace Umpire.Spike.Checking;

public sealed class CheckRun(Architecture architecture, IReadOnlyList<string> projects, string output, Action<string> step) {
    public CheckResult Run() {
        var rules = architecture.Build();
        step("definition");
        var compilations = projects.Select(project => ProjectCompiler.Compile(project, output)).ToList();
        step("compile");
        var root = SourceRoot.Of(projects);
        var types = compilations.SelectMany(compilation => FactReader.Read(compilation, root)).ToList();
        step("facts");
        var bindings = new Bindings(types);
        var findings = rules.SelectMany(rule => rule.Check(bindings)).Distinct().ToList();
        step("check");
        return new CheckResult(bindings, rules, findings);
    }
}
