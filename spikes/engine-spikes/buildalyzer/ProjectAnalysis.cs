using System.Linq;
using Buildalyzer;
using Buildalyzer.Environment;
using Buildalyzer.IO;

namespace Umpire.Spike.Buildalyzer;

public static class ProjectAnalysis {
    public static IAnalyzerResult Analyze(string project) {
        var options = new EnvironmentOptions { Restore = false };
        options.TargetsToBuild.Clear();
        options.TargetsToBuild.Add("Compile");
        options.GlobalProperties["NonExistentFile"] = "__umpire__/__always__";
        return new AnalyzerManager().GetProject(IOPath.Parse(project))!.Build(options).Single();
    }
}
