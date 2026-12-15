using System;
using System.IO;
using Umpire.Spike.Runner;

namespace Umpire.Spike.Reflection;

public static class SourceBuild {
    public static string Build(string project, string output) =>
        Dotnet.Run("build", project, "-t:Build", "-getProperty:TargetPath", "-nologo",
            $"-p:CustomAfterMicrosoftCommonTargets={Path.Combine(AppContext.BaseDirectory, "TypeSource.targets")}",
            $"-p:ArtifactsPath={Path.Combine(output, "sources")}").Trim();
}
