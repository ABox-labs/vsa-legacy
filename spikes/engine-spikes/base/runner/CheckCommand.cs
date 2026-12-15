using System;
using System.IO;
using Umpire.Spike.Binding;
using Umpire.Spike.Checking;
using Umpire.Spike.Facts;

namespace Umpire.Spike.Runner;

public static class CheckCommand {
    public static int Run(string[] args, IFactSource source) =>
        args is ["check", var rules] ? Run(Path.GetFullPath(rules), source) : Usage.Print();

    static int Run(string rulesPath, IFactSource source) {
        var step = new StepClock();
        var rules = new RulesProject(rulesPath);
        rules.Build();
        step.Mark("build");
        var projects = rules.SourceProjects();
        var assembly = RulesLoader.Load(rules.Assembly);
        var definition = RulesLoader.Architecture(assembly).Build();
        step.Mark("load");

        var output = Directory.CreateDirectory(Path.Combine(AppContext.BaseDirectory, "check")).FullName;
        var facts = source.Read(new Sources(rulesPath, projects, SourceRoot.Of(projects)), output, step.Mark);
        var bindings = new Bindings(facts);
        var result = new CheckResult(bindings, definition, Checker.Check(definition, bindings));
        step.Mark("check");

        Report.Print(result, RulesLoader.Concepts(assembly));
        return result.Findings.Count == 0 ? 0 : 1;
    }
}
