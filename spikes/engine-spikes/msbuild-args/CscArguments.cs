using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Umpire.Spike.Runner;

namespace Umpire.Spike.MsbuildArgs;

public static class CscArguments {
    public static IReadOnlyList<string> Of(string project) {
        var json = Dotnet.Run("msbuild", project, "-t:Compile", "-p:SkipCompilerExecution=true", "-p:ProvideCommandLineArgs=true",
            "-p:BuildProjectReferences=false", "-p:NonExistentFile=__umpire__/__always__", "-getItem:CscCommandLineArgs", "-nologo");
        using var document = JsonDocument.Parse(json);
        return [.. document.RootElement.GetProperty("Items").GetProperty("CscCommandLineArgs").EnumerateArray()
            .Select(item => item.GetProperty("Identity").GetString()!)];
    }
}
