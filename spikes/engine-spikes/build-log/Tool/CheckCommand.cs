using System;
using System.Diagnostics;
using System.IO;
using Umpire.Spike.Checking;

namespace Umpire.Spike.Tool;

public static class CheckCommand {
    public static int Run(string rulesPath) {
        var clock = Stopwatch.StartNew();
        void Step(string name) {
            Console.WriteLine($"  {name,-12} {clock.ElapsedMilliseconds,6} ms");
            clock.Restart();
        }

        var rules = new RulesProject(rulesPath);
        rules.Build();
        Step("build");
        var sources = rules.SourceProjects();
        var assembly = RulesLoader.Load(rules.Assembly);
        Step("load");

        var output = Directory.CreateDirectory(Path.Combine(AppContext.BaseDirectory, "check")).FullName;
        var result = new CheckRun(RulesLoader.Architecture(assembly), sources, output, Step).Run();
        Report.Print(result, RulesLoader.Concepts(assembly));
        return result.Findings.Count == 0 ? 0 : 1;
    }
}
