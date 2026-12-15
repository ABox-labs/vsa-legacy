using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Umpire.Spike.Facts;
using Umpire.Spike.Runner;

namespace Umpire.Spike.Reflection;

public static class SourceBuild {
    public static IReadOnlyList<string> Build(Sources sources, string output) {
        var json = Dotnet.Run("build", sources.Entry, "-t:Build", "-getItem:_ResolvedProjectReferencePaths", "-nologo",
            $"-p:CustomAfterMicrosoftCommonTargets={Path.Combine(AppContext.BaseDirectory, "TypeSource.targets")}",
            $"-p:ArtifactsPath={Path.Combine(output, "sources")}");
        var assemblies = JsonDocument.Parse(json).RootElement.GetProperty("Items").GetProperty("_ResolvedProjectReferencePaths").EnumerateArray()
            .ToDictionary(item => item.GetProperty("MSBuildSourceProjectFile").GetString()!, item => item.GetProperty("Identity").GetString()!);
        return [.. sources.Projects.Select(project => assemblies[project])];
    }
}
