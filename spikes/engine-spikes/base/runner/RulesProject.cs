using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Umpire.Spike.Definition;

namespace Umpire.Spike.Runner;

public sealed record RulesProject(string Path) {
    public void Build() => Dotnet.Run("build", Path, "-v:q", "-nologo");

    public string Assembly => Dotnet.Run("msbuild", Path, "-nologo", "-getProperty:TargetPath").Trim();

    public IReadOnlyList<string> SourceProjects() {
        var direct = Items(Query("-getItem:ProjectReference"), "ProjectReference")
            .Select(item => item.GetProperty("FullPath").GetString()!);
        var definition = typeof(Architecture).Assembly.GetName().Name + ".dll";
        var excluded = Items(Query("-t:ResolveProjectReferences", "-p:BuildProjectReferences=false", "-getItem:_ResolvedProjectReferencePaths"), "_ResolvedProjectReferencePaths")
            .Where(item => System.IO.Path.GetFileName(item.GetProperty("Identity").GetString()) == definition)
            .Select(item => item.GetProperty("MSBuildSourceProjectFile").GetString()!);
        return [.. direct.Except(excluded)];
    }

    JsonElement Query(params string[] arguments) =>
        JsonDocument.Parse(Dotnet.Run(["msbuild", Path, "-nologo", .. arguments])).RootElement;

    static IEnumerable<JsonElement> Items(JsonElement result, string name) =>
        result.GetProperty("Items").GetProperty(name).EnumerateArray();
}
