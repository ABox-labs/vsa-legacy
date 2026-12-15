using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Umpire.Spike.Compile;
using Umpire.Spike.Definition;

namespace Umpire.Spike.Tool;

public sealed record RulesProject(string Path) {
    public void Build() => Dotnet.Run("build", Path, "-v:q", "-nologo");

    public string Assembly => Property(Path, "TargetPath");

    public IReadOnlyList<string> SourceProjects() {
        var json = Dotnet.Run("msbuild", Path, "-getItem:ProjectReference", "-nologo");
        var references = JsonDocument.Parse(json).RootElement.GetProperty("Items").GetProperty("ProjectReference");
        return [.. references.EnumerateArray()
            .Select(item => item.GetProperty("FullPath").GetString()!)
            .Where(project => Property(project, "AssemblyName") != typeof(Architecture).Assembly.GetName().Name)];
    }

    static string Property(string project, string name) => Dotnet.Run("msbuild", project, $"-getProperty:{name}", "-nologo").Trim();
}
